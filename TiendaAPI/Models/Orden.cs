using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TiendaAPI.Models;

public class Orden
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("usuarioId")]
    public string UsuarioId { get; set; } = null!;

    [BsonElement("nombreCliente")]
    public string NombreCliente { get; set; } = null!;

    // ⭐ Snapshot completo — la orden guarda TODO aunque productos cambien
    [BsonElement("items")]
    public List<CarritoItem> Items { get; set; } = new();

    [BsonElement("total")]
    public double Total { get; set; }

    [BsonElement("estado")]
    public string Estado { get; set; } = "PENDIENTE"; // PENDIENTE, CONFIRMADO, ENTREGADO, CANCELADO

    [BsonElement("direccionEntrega")]
    public string? DireccionEntrega { get; set; }

    [BsonElement("fechaOrden")]
    public DateTime FechaOrden { get; set; } = DateTime.UtcNow;
}