using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TiendaAPI.Models;

public class Carrito
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("usuarioId")]
    public string UsuarioId { get; set; } = null!;

    // ⭐ Array embebido — todos los items en UN solo documento
    [BsonElement("items")]
    public List<CarritoItem> Items { get; set; } = new();

    [BsonElement("estado")]
    public string Estado { get; set; } = "ACTIVO"; // ACTIVO, CONVERTIDO

    [BsonElement("total")]
    public double Total => Items.Sum(i => i.Subtotal);

    [BsonElement("fechaCreacion")]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [BsonElement("fechaActualizacion")]
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
}