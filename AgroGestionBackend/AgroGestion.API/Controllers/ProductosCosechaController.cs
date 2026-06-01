using AgroGestion.Application.DTOs.ProductosCosecha;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/productos-cosecha")]
[Authorize]
public class ProductosCosechaController : ControllerBase
{
    private readonly IProductoCosechaService _productoCosechaService;

    public ProductosCosechaController(IProductoCosechaService productoCosechaService)
    {
        _productoCosechaService = productoCosechaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var productos = await _productoCosechaService.GetAllAsync();
        return Ok(productos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var producto = await _productoCosechaService.GetByIdAsync(id);

        if (producto == null)
            return NotFound(new { mensaje = "Producto cosechado no encontrado." });

        return Ok(producto);
    }

    [HttpGet("cosecha/{cosechaId}")]
    public async Task<IActionResult> GetByCosecha(Guid cosechaId)
    {
        var productos = await _productoCosechaService.GetByCosechaAsync(cosechaId);
        return Ok(productos);
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductoCosechaRequest request)
    {
        try
        {
            var producto = await _productoCosechaService.CreateAsync(request);
            return Ok(producto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateProductoCosechaRequest request)
    {
        try
        {
            var producto = await _productoCosechaService.UpdateAsync(id, request);

            if (producto == null)
                return NotFound(new { mensaje = "Producto cosechado no encontrado." });

            return Ok(producto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var eliminado = await _productoCosechaService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Producto cosechado no encontrado." });

            return Ok(new { mensaje = "Producto cosechado eliminado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}