using System.Security.Claims;
using AgroGestion.Application.DTOs.Ventas;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VentasController : ControllerBase
{
    private readonly IVentaService _ventaService;

    public VentasController(IVentaService ventaService)
    {
        _ventaService = ventaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ventas = await _ventaService.GetAllAsync();
        return Ok(ventas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var venta = await _ventaService.GetByIdAsync(id);

        if (venta == null)
            return NotFound(new { mensaje = "Venta no encontrada." });

        return Ok(venta);
    }

    [Authorize(Roles = "Administrador,Agricultor")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateVentaRequest request)
    {
        try
        {
            var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioIdClaim))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

            var usuarioId = Guid.Parse(usuarioIdClaim);

            var venta = await _ventaService.CreateAsync(request, usuarioId);
            return Ok(venta);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Agricultor")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateVentaRequest request)
    {
        try
        {
            var venta = await _ventaService.UpdateAsync(id, request);

            if (venta == null)
                return NotFound(new { mensaje = "Venta no encontrada." });

            return Ok(venta);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Agricultor")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var eliminado = await _ventaService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Venta no encontrada." });

            return Ok(new { mensaje = "Venta eliminada correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}