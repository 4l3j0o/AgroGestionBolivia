using AgroGestion.Application.DTOs.Cultivos;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class CultivoService : ICultivoService
{
    private readonly AppDbContext _context;

    public CultivoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CultivoResponse>> GetAllAsync()
    {
        return await _context.Cultivos
            .OrderBy(c => c.Nombre)
            .Select(c => new CultivoResponse
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                DiasEstimadosCosecha = c.DiasEstimadosCosecha,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CultivoResponse?> GetByIdAsync(Guid id)
    {
        var cultivo = await _context.Cultivos.FindAsync(id);

        if (cultivo == null)
            return null;

        return new CultivoResponse
        {
            Id = cultivo.Id,
            Nombre = cultivo.Nombre,
            Descripcion = cultivo.Descripcion,
            DiasEstimadosCosecha = cultivo.DiasEstimadosCosecha,
            CreatedAt = cultivo.CreatedAt
        };
    }

    public async Task<CultivoResponse> CreateAsync(CreateCultivoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new Exception("El nombre del cultivo es obligatorio.");

        if (request.DiasEstimadosCosecha <= 0)
            throw new Exception("Los días estimados de cosecha deben ser mayores a cero.");

        var existeCultivo = await _context.Cultivos
            .AnyAsync(c => c.Nombre.ToLower() == request.Nombre.ToLower());

        if (existeCultivo)
            throw new Exception("Ya existe un cultivo registrado con ese nombre.");

        var cultivo = new Cultivo
        {
            Id = Guid.NewGuid(),
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion,
            DiasEstimadosCosecha = request.DiasEstimadosCosecha,
            CreatedAt = DateTime.UtcNow
        };

        _context.Cultivos.Add(cultivo);
        await _context.SaveChangesAsync();

        return new CultivoResponse
        {
            Id = cultivo.Id,
            Nombre = cultivo.Nombre,
            Descripcion = cultivo.Descripcion,
            DiasEstimadosCosecha = cultivo.DiasEstimadosCosecha,
            CreatedAt = cultivo.CreatedAt
        };
    }

    public async Task<CultivoResponse?> UpdateAsync(Guid id, UpdateCultivoRequest request)
    {
        var cultivo = await _context.Cultivos.FindAsync(id);

        if (cultivo == null)
            return null;

        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new Exception("El nombre del cultivo es obligatorio.");

        if (request.DiasEstimadosCosecha <= 0)
            throw new Exception("Los días estimados de cosecha deben ser mayores a cero.");

        var nombreDuplicado = await _context.Cultivos
            .AnyAsync(c => c.Id != id && c.Nombre.ToLower() == request.Nombre.ToLower());

        if (nombreDuplicado)
            throw new Exception("Ya existe otro cultivo con ese nombre.");

        cultivo.Nombre = request.Nombre.Trim();
        cultivo.Descripcion = request.Descripcion;
        cultivo.DiasEstimadosCosecha = request.DiasEstimadosCosecha;

        await _context.SaveChangesAsync();

        return new CultivoResponse
        {
            Id = cultivo.Id,
            Nombre = cultivo.Nombre,
            Descripcion = cultivo.Descripcion,
            DiasEstimadosCosecha = cultivo.DiasEstimadosCosecha,
            CreatedAt = cultivo.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var cultivo = await _context.Cultivos.FindAsync(id);

        if (cultivo == null)
            return false;

        var tieneSiembras = await _context.Siembras
            .AnyAsync(s => s.CultivoId == id);

        if (tieneSiembras)
            throw new Exception("No se puede eliminar el cultivo porque tiene siembras asociadas.");

        _context.Cultivos.Remove(cultivo);
        await _context.SaveChangesAsync();

        return true;
    }
}