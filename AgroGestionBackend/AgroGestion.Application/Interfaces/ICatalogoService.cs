using AgroGestion.Application.DTOs.Catalogos;

namespace AgroGestion.Application.Interfaces;

public interface ICatalogoService
{
    Task<List<CatalogoResponse>> GetRolesAsync();
    Task<List<CatalogoResponse>> GetEstadosSiembraAsync();
    Task<List<CatalogoResponse>> GetMetodosRiegoAsync();
    Task<List<UnidadMedidaResponse>> GetUnidadesMedidaAsync();
}