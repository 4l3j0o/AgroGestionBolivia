using AgroGestion.Application.DTOs.Siembras;

namespace AgroGestion.Application.Interfaces;

public interface ISiembraService
{
    Task<List<SiembraResponse>> GetAllAsync();
    Task<SiembraResponse?> GetByIdAsync(Guid id);
    Task<SiembraResponse> CreateAsync(CreateSiembraRequest request, Guid usuarioId);
    Task<SiembraResponse?> UpdateAsync(Guid id, UpdateSiembraRequest request);
    Task<SiembraResponse?> CancelAsync(Guid id, CancelSiembraRequest request);
    Task<bool> DeleteAsync(Guid id);
}