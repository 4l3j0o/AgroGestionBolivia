using System.Security.Claims;
using AgroGestion.Application.DTOs.Siembras;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SiembrasController : ControllerBase
{
    private readonly ISiembraService _siembraService;

    public SiembrasController(ISiembraService siembraService)
    {
        _siembraService = siembraService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var siembras = await _siembraService.GetAllAsync();
        return Ok(siembras);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var siembra = await _siembraService.GetByIdAsync(id);

        if (siembra == null)
            return NotFound(new { mensaje = "Siembra no encontrada." });

        return Ok(siembra);
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateSiembraRequest request)
    {
        try
        {
            var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioIdClaim))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

            var usuarioId = Guid.Parse(usuarioIdClaim);

            var siembra = await _siembraService.CreateAsync(request, usuarioId);
            return Ok(siembra);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateSiembraRequest request)
    {
        try
        {
            var siembra = await _siembraService.UpdateAsync(id, request);

            if (siembra == null)
                return NotFound(new { mensaje = "Siembra no encontrada." });

            return Ok(siembra);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}/cancelar")]
    public async Task<IActionResult> Cancel(Guid id, CancelSiembraRequest request)
    {
        try
        {
            var siembra = await _siembraService.CancelAsync(id, request);

            if (siembra == null)
                return NotFound(new { mensaje = "Siembra no encontrada." });

            return Ok(siembra);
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
            var eliminado = await _siembraService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Siembra no encontrada." });

            return Ok(new { mensaje = "Siembra eliminada correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}