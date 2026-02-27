using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TiendaAPI.Models;

public class Producto
{
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("nombre")]
    public string Nombre { get; set; } = null!;

    [BsonElement("descripcion")]
    public string? Descripcion { get; set; }

    [BsonElement("precio")]
    public double Precio { get; set; }

    [BsonElement("stock")]
    public int Stock { get; set; }

    [BsonElement("activo")]
    public bool Activo { get; set; }

    [BsonIgnore]
    public string? CategoriaId { get; set; }

    [BsonIgnore]
    public string? CategoriaNombre { get; set; }

    [BsonElement("tags")]
    public List<string>? Tags { get; set; }

    [BsonElement("atributosExtras")]
    public Dictionary<string, string>? AtributosExtras { get; set; }

    // Al final de Producto.cs agrega esto
    [BsonExtraElements]
    public BsonDocument? CamposExtra { get; set; }
}