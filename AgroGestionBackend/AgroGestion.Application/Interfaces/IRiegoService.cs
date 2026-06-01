using AgroGestion.Application.DTOs.Riegos;

namespace AgroGestion.Application.Interfaces;

public interface IRiegoService
{
    Task<List<RiegoResponse>> GetAllAsync();
    Task<List<RiegoResponse>> GetBySiembraAsync(Guid siembraId);
    Task<RiegoResponse?> GetByIdAsync(Guid id);
    Task<RiegoResponse> CreateAsync(CreateRiegoRequest request);
    Task<RiegoResponse?> UpdateAsync(Guid id, UpdateRiegoRequest request);
    Task<bool> DeleteAsync(Guid id);
}