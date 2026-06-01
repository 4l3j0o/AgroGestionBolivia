using AgroGestion.Application.DTOs.ProductosCosecha;

namespace AgroGestion.Application.Interfaces;

public interface IProductoCosechaService
{
    Task<List<ProductoCosechaResponse>> GetAllAsync();
    Task<List<ProductoCosechaResponse>> GetByCosechaAsync(Guid cosechaId);
    Task<ProductoCosechaResponse?> GetByIdAsync(Guid id);
    Task<ProductoCosechaResponse> CreateAsync(CreateProductoCosechaRequest request);
    Task<ProductoCosechaResponse?> UpdateAsync(Guid id, UpdateProductoCosechaRequest request);
    Task<bool> DeleteAsync(Guid id);
}