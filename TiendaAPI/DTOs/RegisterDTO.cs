namespace TiendaAPI.DTOs;

public class RegisterDTO
{
    public string Nombre { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}