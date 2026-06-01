using AgroGestion.Application.DTOs.Cosechas;

namespace AgroGestion.Application.Interfaces;

public interface ICosechaService
{
    Task<List<CosechaResponse>> GetAllAsync();
    Task<CosechaResponse?> GetByIdAsync(Guid id);
    Task<CosechaResponse> CreateAsync(CreateCosechaRequest request);
    Task<CosechaResponse?> UpdateAsync(Guid id, UpdateCosechaRequest request);
    Task<bool> DeleteAsync(Guid id);
}