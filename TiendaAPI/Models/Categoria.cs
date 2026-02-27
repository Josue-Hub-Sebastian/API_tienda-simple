using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TiendaAPI.Models;

public class Categoria
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("nombre")]
    public string? Nombre { get; set; }

    [BsonElement("descripcion")]
    public string? Descripcion { get; set; }

    [BsonElement("icono")]
    public string? Icono { get; set; }  // ← esto faltaba

    // Por si MongoDB tiene algún campo extra que no conocemos, lo ignoramos
    [BsonExtraElements]
    public BsonDocument? CamposExtra { get; set; }
}