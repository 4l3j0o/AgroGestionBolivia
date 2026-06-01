using AgroGestion.Application.DTOs.Cultivos;

namespace AgroGestion.Application.Interfaces;

public interface ICultivoService
{
    Task<List<CultivoResponse>> GetAllAsync();
    Task<CultivoResponse?> GetByIdAsync(Guid id);
    Task<CultivoResponse> CreateAsync(CreateCultivoRequest request);
    Task<CultivoResponse?> UpdateAsync(Guid id, UpdateCultivoRequest request);
    Task<bool> DeleteAsync(Guid id);
}