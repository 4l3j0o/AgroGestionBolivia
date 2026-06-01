using AgroGestion.Application.DTOs.Parcelas;

namespace AgroGestion.Application.Interfaces;

public interface IParcelaService
{
    Task<List<ParcelaResponse>> GetAllAsync();
    Task<ParcelaResponse?> GetByIdAsync(Guid id);
    Task<ParcelaResponse> CreateAsync(CreateParcelaRequest request, Guid usuarioId);
    Task<ParcelaResponse?> UpdateAsync(Guid id, UpdateParcelaRequest request);
    Task<bool> DeleteAsync(Guid id);
}