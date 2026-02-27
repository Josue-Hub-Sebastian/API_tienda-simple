using Microsoft.AspNetCore.Mvc;
using TiendaAPI.Services;

namespace TiendaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductoController : ControllerBase
{
    private readonly ProductoService _productoService;

    public ProductoController(ProductoService productoService) =>
        _productoService = productoService;

    [HttpGet]
    public async Task<IActionResult> GetTodos() =>
        Ok(await _productoService.ObtenerTodos());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPorId(string id)
    {
        var producto = await _productoService.ObtenerPorId(id);
        return producto == null ? NotFound() : Ok(producto);
    }

    [HttpGet("buscar/{termino}")]
    public async Task<IActionResult> Buscar(string termino) =>
        Ok(await _productoService.Buscar(termino));
}