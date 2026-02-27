using Microsoft.AspNetCore.Mvc;
using TiendaAPI.DTOs;
using TiendaAPI.Services;

namespace TiendaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService) =>
        _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        var token = await _authService.Login(dto);
        if (token == null)
            return Unauthorized(new { mensaje = "Credenciales incorrectas" });

        return Ok(new { token, mensaje = "Login exitoso" });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
    {
        var token = await _authService.Registrar(dto);
        if (token == null)
            return BadRequest(new { mensaje = "El email ya está registrado" });

        return Ok(new { token, mensaje = "Registro exitoso" });
    }
}