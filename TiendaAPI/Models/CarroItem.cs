using MongoDB.Bson.Serialization.Attributes;

namespace TiendaAPI.Models;

// Este NO es una colección, es un subdocumento embebido dentro de Carrito
public class CarritoItem
{
    [BsonElement("productoId")]
    public string ProductoId { get; set; } = null!;

    [BsonElement("nombre")]
    public string Nombre { get; set; } = null!;

    // ⭐ PATRÓN IMPORTANTE: guardamos snapshot del precio actual
    // Si el precio cambia mañana, el carrito mantiene el precio de cuando se agregó
    [BsonElement("precioUnitario")]
    public double PrecioUnitario { get; set; }

    [BsonElement("cantidad")]
    public int Cantidad { get; set; }

    [BsonElement("subtotal")]
    public double Subtotal => PrecioUnitario * Cantidad;
}