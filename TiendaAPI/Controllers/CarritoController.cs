using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TiendaAPI.DTOs;
using TiendaAPI.Services;

namespace TiendaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // ⭐ Solo usuarios con JWT válido
public class CarritoController : ControllerBase
{
    private readonly CarritoService _carritoService;

    public CarritoController(CarritoService carritoService) =>
        _carritoService = carritoService;

    // Obtener el ID del usuario del token JWT
    private string UsuarioId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetCarrito() =>
        Ok(await _carritoService.ObtenerOCrear(UsuarioId));

    [HttpPost("agregar")]
    public async Task<IActionResult> Agregar([FromBody] AgregarItemDTO dto)
    {
        var carrito = await _carritoService.AgregarItem(UsuarioId, dto.ProductoId, dto.Cantidad);
        if (carrito == null)
            return BadRequest(new { mensaje = "Producto no disponible o sin stock suficiente" });

        return Ok(carrito);
    }

    [HttpDelete("eliminar/{productoId}")]
    public async Task<IActionResult> Eliminar(string productoId) =>
        Ok(await _carritoService.EliminarItem(UsuarioId, productoId));
}