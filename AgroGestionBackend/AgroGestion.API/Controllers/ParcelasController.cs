using System.Security.Claims;
using AgroGestion.Application.DTOs.Parcelas;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ParcelasController : ControllerBase
{
    private readonly IParcelaService _parcelaService;

    public ParcelasController(IParcelaService parcelaService)
    {
        _parcelaService = parcelaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var parcelas = await _parcelaService.GetAllAsync();
        return Ok(parcelas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var parcela = await _parcelaService.GetByIdAsync(id);

        if (parcela == null)
            return NotFound(new { mensaje = "Parcela no encontrada." });

        return Ok(parcela);
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola,Agricultor")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateParcelaRequest request)
    {
        try
        {
            var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioIdClaim))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario autenticado." });

            var usuarioId = Guid.Parse(usuarioIdClaim);

            var parcela = await _parcelaService.CreateAsync(request, usuarioId);
            return Ok(parcela);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [Authorize(Roles = "Administrador,Técnico Agrícola")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateParcelaRequest request)
    {
        try
        {
            var parcela = await _parcelaService.UpdateAsync(id, request);

            if (parcela == null)
                return NotFound(new { mensaje = "Parcela no encontrada." });

            return Ok(parcela);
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
            var eliminado = await _parcelaService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Parcela no encontrada." });

            return Ok(new { mensaje = "Parcela eliminada correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}