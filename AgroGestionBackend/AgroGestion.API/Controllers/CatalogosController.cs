using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CatalogosController : ControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public CatalogosController(ICatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _catalogoService.GetRolesAsync();
        return Ok(roles);
    }

    [HttpGet("estados-siembra")]
    public async Task<IActionResult> GetEstadosSiembra()
    {
        var estados = await _catalogoService.GetEstadosSiembraAsync();
        return Ok(estados);
    }

    [HttpGet("metodos-riego")]
    public async Task<IActionResult> GetMetodosRiego()
    {
        var metodos = await _catalogoService.GetMetodosRiegoAsync();
        return Ok(metodos);
    }

    [HttpGet("unidades-medida")]
    public async Task<IActionResult> GetUnidadesMedida()
    {
        var unidades = await _catalogoService.GetUnidadesMedidaAsync();
        return Ok(unidades);
    }
}