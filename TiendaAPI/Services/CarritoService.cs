using MongoDB.Bson;
using MongoDB.Driver;
using TiendaAPI.Models;
using TiendaAPI.Settings;

namespace TiendaAPI.Services;

public class CarritoService
{
    private readonly IMongoCollection<Carrito> _carritos;
    // ⭐ BsonDocument en vez de Producto — para evitar el error del DBRef
    private readonly IMongoCollection<BsonDocument> _productosRaw;

    public CarritoService(IConfiguration config)
    {
        var settings = config.GetSection("MongoDB").Get<MongoSettings>()!;
        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);
        _carritos = db.GetCollection<Carrito>("carritos");
        _productosRaw = db.GetCollection<BsonDocument>("productos");
    }

    public async Task<Carrito> ObtenerOCrear(string usuarioId)
    {
        var carrito = await _carritos
            .Find(c => c.UsuarioId == usuarioId && c.Estado == "ACTIVO")
            .FirstOrDefaultAsync();

        if (carrito == null)
        {
            carrito = new Carrito { UsuarioId = usuarioId };
            await _carritos.InsertOneAsync(carrito);
        }
        return carrito;
    }

    public async Task<Carrito?> AgregarItem(string usuarioId, string productoId, int cantidad)
    {
        // Buscar producto como BsonDocument para evitar el DBRef de Spring
        var filter = Builders<BsonDocument>.Filter.And(
            Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(productoId)),
            Builders<BsonDocument>.Filter.Eq("activo", true)
        );
        var doc = await _productosRaw.Find(filter).FirstOrDefaultAsync();

        if (doc == null) return null;

        int stock = doc.GetValue("stock", 0).AsInt32;
        if (stock < cantidad) return null;

        string nombre = doc.GetValue("nombre", "").AsString;
        double precio = doc.GetValue("precio", 0.0).ToDouble();

        var carrito = await ObtenerOCrear(usuarioId);
        var itemExistente = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);

        if (itemExistente != null)
        {
            var filterCarrito = Builders<Carrito>.Filter.And(
                Builders<Carrito>.Filter.Eq(c => c.Id, carrito.Id),
                Builders<Carrito>.Filter.ElemMatch(c => c.Items,
                    i => i.ProductoId == productoId)
            );
            var update = Builders<Carrito>.Update
                .Set("items.$.cantidad", itemExistente.Cantidad + cantidad)
                .Set(c => c.FechaActualizacion, DateTime.UtcNow);

            await _carritos.UpdateOneAsync(filterCarrito, update);
        }
        else
        {
            var nuevoItem = new CarritoItem
            {
                ProductoId = productoId,
                Nombre = nombre,
                PrecioUnitario = precio,
                Cantidad = cantidad
            };

            var update = Builders<Carrito>.Update
                .Push(c => c.Items, nuevoItem)
                .Set(c => c.FechaActualizacion, DateTime.UtcNow);

            await _carritos.UpdateOneAsync(
                Builders<Carrito>.Filter.Eq(c => c.Id, carrito.Id), update);
        }

        return await ObtenerOCrear(usuarioId);
    }

    public async Task<Carrito?> EliminarItem(string usuarioId, string productoId)
    {
        var carrito = await ObtenerOCrear(usuarioId);

        var update = Builders<Carrito>.Update
            .PullFilter(c => c.Items, i => i.ProductoId == productoId)
            .Set(c => c.FechaActualizacion, DateTime.UtcNow);

        await _carritos.UpdateOneAsync(
            Builders<Carrito>.Filter.Eq(c => c.Id, carrito.Id), update);

        return await ObtenerOCrear(usuarioId);
    }

    public async Task VaciarCarrito(string carritoId)
    {
        var update = Builders<Carrito>.Update
            .Set(c => c.Items, new List<CarritoItem>())
            .Set(c => c.Estado, "CONVERTIDO");

        await _carritos.UpdateOneAsync(
            Builders<Carrito>.Filter.Eq(c => c.Id, carritoId), update);
    }
}