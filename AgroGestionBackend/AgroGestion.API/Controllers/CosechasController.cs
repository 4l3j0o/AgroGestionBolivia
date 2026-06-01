using AgroGestion.Application.DTOs.Cosechas;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CosechasController : ControllerBase
{
    private readonly ICosechaService _cosechaService;

    public CosechasController(ICosechaService cosechaService)
    {
        _cosechaService = cosechaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cosechas = await _cosechaService.GetAllAsync();
        return Ok(cosechas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var cosecha = await _cosechaService.GetByIdAsync(id);

        if (cosecha == null)
            return NotFound(new { mensaje = "Cosecha no encontrada." });

        return Ok(cosecha);
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateCosechaRequest request)
    {
        try
        {
            var cosecha = await _cosechaService.CreateAsync(request);
            return Ok(cosecha);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateCosechaRequest request)
    {
        try
        {
            var cosecha = await _cosechaService.UpdateAsync(id, request);

            if (cosecha == null)
                return NotFound(new { mensaje = "Cosecha no encontrada." });

            return Ok(cosecha);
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
            var eliminado = await _cosechaService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Cosecha no encontrada." });

            return Ok(new { mensaje = "Cosecha eliminada correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}