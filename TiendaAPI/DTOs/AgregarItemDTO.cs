namespace TiendaAPI.DTOs;

public class AgregarItemDTO
{
    public string ProductoId { get; set; } = null!;
    public int Cantidad { get; set; } = 1;
}