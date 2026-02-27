using MongoDB.Bson;
using MongoDB.Driver;
using TiendaAPI.Models;
using TiendaAPI.Settings;

namespace TiendaAPI.Services;

public class OrdenService
{
    private readonly IMongoCollection<Orden> _ordenes;
    private readonly IMongoCollection<BsonDocument> _productosRaw;
    private readonly CarritoService _carritoService;

    public OrdenService(IConfiguration config, CarritoService carritoService)
    {
        var settings = config.GetSection("MongoDB").Get<MongoSettings>()!;
        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        _ordenes = db.GetCollection<Orden>("ordenes");
        _productosRaw = db.GetCollection<BsonDocument>("productos");
        _carritoService = carritoService;
    }

    public async Task<Orden?> Checkout(string usuarioId, string nombreCliente, string? direccion)
    {
        var carrito = await _carritoService.ObtenerOCrear(usuarioId);
        if (!carrito.Items.Any()) return null;

        // ⭐ Verificar stock de cada item antes de confirmar
        foreach (var item in carrito.Items)
        {
            var filtroProducto = Builders<BsonDocument>.Filter.Eq(
                "_id", ObjectId.Parse(item.ProductoId));
            var doc = await _productosRaw.Find(filtroProducto).FirstOrDefaultAsync();

            if (doc == null)
                throw new Exception($"Producto '{item.Nombre}' ya no existe");

            int stockActual = doc.GetValue("stock", 0).AsInt32;
            if (stockActual < item.Cantidad)
                throw new Exception($"Stock insuficiente para '{item.Nombre}'. " +
                                    $"Disponible: {stockActual}, solicitado: {item.Cantidad}");
        }

        // ⭐ Crear la orden
        var orden = new Orden
        {
            UsuarioId = usuarioId,
            NombreCliente = nombreCliente,
            Items = carrito.Items,
            Total = carrito.Total,
            DireccionEntrega = direccion
        };

        await _ordenes.InsertOneAsync(orden);

        // ⭐ Descontar stock de cada producto con $inc
        foreach (var item in carrito.Items)
        {
            var filtroProducto = Builders<BsonDocument>.Filter.Eq(
                "_id", ObjectId.Parse(item.ProductoId));

            // $inc con valor negativo = restar
            var updateStock = Builders<BsonDocument>.Update
                .Inc("stock", -item.Cantidad)
                .Set("fechaActualizacion", DateTime.UtcNow);

            await _productosRaw.UpdateOneAsync(filtroProducto, updateStock);
        }

        // Vaciar carrito
        await _carritoService.VaciarCarrito(carrito.Id!);

        return orden;
    }

    public async Task<List<Orden>> MisOrdenes(string usuarioId) =>
        await _ordenes
            .Find(o => o.UsuarioId == usuarioId)
            .SortByDescending(o => o.FechaOrden)
            .ToListAsync();
}