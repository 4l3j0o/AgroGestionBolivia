using AgroGestion.Application.DTOs.Reportes;

namespace AgroGestion.Application.Interfaces;

public interface IReporteService
{
    Task<DashboardResponse> GetDashboardAsync();
    Task<List<ProduccionPorCultivoResponse>> GetProduccionPorCultivoAsync();
    Task<List<VentasPorCultivoResponse>> GetVentasPorCultivoAsync();
    Task<HistorialParcelaResponse?> GetHistorialParcelaAsync(Guid parcelaId);
}