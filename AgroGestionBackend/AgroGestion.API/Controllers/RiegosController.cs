using AgroGestion.Application.DTOs.Riegos;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RiegosController : ControllerBase
{
    private readonly IRiegoService _riegoService;

    public RiegosController(IRiegoService riegoService)
    {
        _riegoService = riegoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var riegos = await _riegoService.GetAllAsync();
        return Ok(riegos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var riego = await _riegoService.GetByIdAsync(id);

        if (riego == null)
            return NotFound(new { mensaje = "Riego no encontrado." });

        return Ok(riego);
    }

    [HttpGet("siembra/{siembraId}")]
    public async Task<IActionResult> GetBySiembra(Guid siembraId)
    {
        var riegos = await _riegoService.GetBySiembraAsync(siembraId);
        return Ok(riegos);
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateRiegoRequest request)
    {
        try
        {
            var riego = await _riegoService.CreateAsync(request);
            return Ok(riego);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateRiegoRequest request)
    {
        try
        {
            var riego = await _riegoService.UpdateAsync(id, request);

            if (riego == null)
                return NotFound(new { mensaje = "Riego no encontrado." });

            return Ok(riego);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var eliminado = await _riegoService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Riego no encontrado." });

            return Ok(new { mensaje = "Riego eliminado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}