using AgroGestion.Application.DTOs.Ventas;

namespace AgroGestion.Application.Interfaces;

public interface IVentaService
{
    Task<List<VentaResponse>> GetAllAsync();
    Task<VentaResponse?> GetByIdAsync(Guid id);
    Task<VentaResponse> CreateAsync(CreateVentaRequest request, Guid usuarioId);
    Task<VentaResponse?> UpdateAsync(Guid id, UpdateVentaRequest request);
    Task<bool> DeleteAsync(Guid id);
}