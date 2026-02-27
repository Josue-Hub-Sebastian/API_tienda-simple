using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TiendaAPI.Services;

namespace TiendaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdenController : ControllerBase
{
    private readonly OrdenService _ordenService;
    public OrdenController(OrdenService ordenService) =>
        _ordenService = ordenService;

    private string UsuarioId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string NombreUsuario =>
        User.FindFirstValue(ClaimTypes.Name)!;

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] string? direccion)
    {
        try
        {
            var orden = await _ordenService.Checkout(UsuarioId, NombreUsuario, direccion);
            if (orden == null)
                return BadRequest(new { mensaje = "El carrito está vacío" });

            return Ok(orden);
        }
        catch (Exception ex)
        {
            //SI NO HAY STOCK 
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpGet("mis-ordenes")]
    public async Task<IActionResult> MisOrdenes() =>
        Ok(await _ordenService.MisOrdenes(UsuarioId));
}