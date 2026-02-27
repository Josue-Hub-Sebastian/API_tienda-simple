using MongoDB.Bson;
using MongoDB.Driver;
using TiendaAPI.Models;
using TiendaAPI.Settings;

namespace TiendaAPI.Services;

public class ProductoService
{
    private readonly IMongoCollection<BsonDocument> _productosRaw;
    private readonly IMongoCollection<Categoria> _categorias;
    private readonly string _connStr;
    private readonly string _dbName;

    public ProductoService(IConfiguration config)
    {
        var settings = config.GetSection("MongoDB").Get<MongoSettings>()!;
        _connStr = settings.ConnectionString;
        _dbName = settings.DatabaseName;

        var client = new MongoClient(settings.ConnectionString);
        var db = client.GetDatabase(settings.DatabaseName);

        // Leemos como BsonDocument para manejar el DBRef de Spring manualmente
        _productosRaw = db.GetCollection<BsonDocument>("productos");
        _categorias = db.GetCollection<Categoria>("categorias");
    }

    private async Task<Producto> MapearProducto(BsonDocument doc)
    {
        var producto = new Producto
        {
            Id = doc["_id"].AsObjectId.ToString(),
            Nombre = doc.GetValue("nombre", "").AsString,
            Descripcion = doc.Contains("descripcion") && doc["descripcion"].BsonType == BsonType.String
                ? doc["descripcion"].AsString : null,
            Precio = doc.GetValue("precio", 0.0).ToDouble(),
            Stock = doc.GetValue("stock", 0).AsInt32,
            Activo = doc.GetValue("activo", true).AsBoolean,
        };

        // Resolver DBRef de Spring — puede venir de varias formas
        if (doc.Contains("categoria") && doc["categoria"].BsonType == BsonType.Document)
        {
            var catDoc = doc["categoria"].AsBsonDocument;

            string? catId = null;

            // Forma 1: { "$id": ObjectId(...) }
            if (catDoc.Contains("$id") && catDoc["$id"].BsonType == BsonType.ObjectId)
                catId = catDoc["$id"].AsObjectId.ToString();

            // Forma 2: { "$id": { "$oid": "..." } }
            else if (catDoc.Contains("$id") && catDoc["$id"].BsonType == BsonType.Document)
                catId = catDoc["$id"].AsBsonDocument.GetValue("$oid", "").AsString;

            // Forma 3: { "_id": ObjectId(...) } directo
            else if (catDoc.Contains("_id") && catDoc["_id"].BsonType == BsonType.ObjectId)
                catId = catDoc["_id"].AsObjectId.ToString();

            if (!string.IsNullOrEmpty(catId) && catId.Length == 24)
            {
                var cat = await _categorias
                    .Find(Builders<Categoria>.Filter.Eq("_id", ObjectId.Parse(catId)))
                    .FirstOrDefaultAsync();
                producto.CategoriaNombre = cat?.Nombre;
                producto.CategoriaId = catId;
            }
        }

        // Tags
        if (doc.Contains("tags") && doc["tags"].BsonType == BsonType.Array)
            producto.Tags = doc["tags"].AsBsonArray
                .Select(t => t.AsString).ToList();

        // AtributosExtras
        if (doc.Contains("atributosExtras") && doc["atributosExtras"].BsonType == BsonType.Document)
            producto.AtributosExtras = doc["atributosExtras"].AsBsonDocument
                .Elements.ToDictionary(e => e.Name, e => e.Value.ToString()!);

        return producto;
    }

    public async Task<List<Producto>> ObtenerTodos()
    {
        var docs = await _productosRaw
            .Find(Builders<BsonDocument>.Filter.Eq("activo", true))
            .ToListAsync();

        var tareas = docs.Select(MapearProducto);
        return (await Task.WhenAll(tareas)).ToList();
    }

    public async Task<Producto?> ObtenerPorId(string id)
    {
        var filter = Builders<BsonDocument>.Filter
            .Eq("_id", ObjectId.Parse(id));
        var doc = await _productosRaw.Find(filter).FirstOrDefaultAsync();
        return doc == null ? null : await MapearProducto(doc);
    }

    public async Task<List<Producto>> Buscar(string termino)
    {
        var filter = Builders<BsonDocument>.Filter.And(
            Builders<BsonDocument>.Filter.Eq("activo", true),
            Builders<BsonDocument>.Filter.Regex("nombre",
                new BsonRegularExpression(termino, "i"))
        );
        var docs = await _productosRaw.Find(filter).ToListAsync();
        var tareas = docs.Select(MapearProducto);
        return (await Task.WhenAll(tareas)).ToList();
    }
}