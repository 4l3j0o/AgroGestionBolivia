using AgroGestion.Application.DTOs.Catalogos;
using AgroGestion.Application.Interfaces;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class CatalogoService : ICatalogoService
{
    private readonly AppDbContext _context;

    public CatalogoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CatalogoResponse>> GetRolesAsync()
    {
        return await _context.Roles
            .OrderBy(r => r.Id)
            .Select(r => new CatalogoResponse
            {
                Id = r.Id,
                Nombre = r.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoResponse>> GetEstadosSiembraAsync()
    {
        return await _context.EstadosSiembra
            .OrderBy(e => e.Id)
            .Select(e => new CatalogoResponse
            {
                Id = e.Id,
                Nombre = e.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<CatalogoResponse>> GetMetodosRiegoAsync()
    {
        return await _context.MetodosRiego
            .OrderBy(m => m.Id)
            .Select(m => new CatalogoResponse
            {
                Id = m.Id,
                Nombre = m.Nombre
            })
            .ToListAsync();
    }

    public async Task<List<UnidadMedidaResponse>> GetUnidadesMedidaAsync()
    {
        return await _context.UnidadesMedida
            .OrderBy(u => u.Id)
            .Select(u => new UnidadMedidaResponse
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Abreviatura = u.Abreviatura
            })
            .ToListAsync();
    }
}