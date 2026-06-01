using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _reporteService;

    public ReportesController(IReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var dashboard = await _reporteService.GetDashboardAsync();
        return Ok(dashboard);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("produccion-por-cultivo")]
    public async Task<IActionResult> ProduccionPorCultivo()
    {
        var reporte = await _reporteService.GetProduccionPorCultivoAsync();
        return Ok(reporte);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("ventas-por-cultivo")]
    public async Task<IActionResult> VentasPorCultivo()
    {
        var reporte = await _reporteService.GetVentasPorCultivoAsync();
        return Ok(reporte);
    }

    [HttpGet("historial-parcela/{parcelaId}")]
    public async Task<IActionResult> HistorialParcela(Guid parcelaId)
    {
        var historial = await _reporteService.GetHistorialParcelaAsync(parcelaId);

        if (historial == null)
            return NotFound(new { mensaje = "Parcela no encontrada." });

        return Ok(historial);
    }
}