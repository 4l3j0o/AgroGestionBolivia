using AgroGestion.Application.DTOs.Cultivos;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CultivosController : ControllerBase
{
    private readonly ICultivoService _cultivoService;

    public CultivosController(ICultivoService cultivoService)
    {
        _cultivoService = cultivoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cultivos = await _cultivoService.GetAllAsync();
        return Ok(cultivos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var cultivo = await _cultivoService.GetByIdAsync(id);

        if (cultivo == null)
            return NotFound(new { mensaje = "Cultivo no encontrado." });

        return Ok(cultivo);
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateCultivoRequest request)
    {
        try
        {
            var cultivo = await _cultivoService.CreateAsync(request);
            return Ok(cultivo);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateCultivoRequest request)
    {
        try
        {
            var cultivo = await _cultivoService.UpdateAsync(id, request);

            if (cultivo == null)
                return NotFound(new { mensaje = "Cultivo no encontrado." });

            return Ok(cultivo);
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
            var eliminado = await _cultivoService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Cultivo no encontrado." });

            return Ok(new { mensaje = "Cultivo eliminado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}