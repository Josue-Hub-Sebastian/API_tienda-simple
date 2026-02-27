using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace TiendaAPI.Models
{
    public class Usuario
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nombre")]
        public string Nombre { get; set; } = null!;
        
        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("password")]
        public string Password { get; set; } = null!; // Bcrypt :v

        [BsonElement("rol")]
        public string Rol { get; set; } = null!; // admin, cliente, etc.


        [BsonElement("activo")]
        public bool Activo { get; set; } = true;

        [BsonElement("fechaRegistro")]
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    }
}
