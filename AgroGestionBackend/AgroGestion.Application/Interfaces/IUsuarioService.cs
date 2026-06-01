using AgroGestion.Application.DTOs.Usuarios;

namespace AgroGestion.Application.Interfaces;

public interface IUsuarioService
{
    Task<List<UsuarioResponse>> GetAllAsync();
    Task<UsuarioResponse?> GetByIdAsync(Guid id);
    Task<List<UsuarioResponse>> SearchAsync(string texto);
    Task<UsuarioResponse?> UpdateAsync(Guid id, UpdateUsuarioRequest request);
    Task<bool> DeleteAsync(Guid id);
}