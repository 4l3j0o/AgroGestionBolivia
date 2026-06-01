using AgroGestion.Application.DTOs.Cosechas;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class CosechaService : ICosechaService
{
    private readonly AppDbContext _context;

    private const int EstadoActiva = 1;
    private const int EstadoCosechada = 2;

    public CosechaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CosechaResponse>> GetAllAsync()
    {
        return await _context.Cosechas
            .Include(c => c.Siembra)
                .ThenInclude(s => s!.Parcela)
            .Include(c => c.Siembra)
                .ThenInclude(s => s!.Cultivo)
            .Include(c => c.Siembra)
                .ThenInclude(s => s!.Estado)
            .OrderByDescending(c => c.Fecha)
            .Select(c => new CosechaResponse
            {
                Id = c.Id,
                SiembraId = c.SiembraId,
                ParcelaId = c.Siembra != null ? c.Siembra.ParcelaId : Guid.Empty,
                ParcelaNombre = c.Siembra != null && c.Siembra.Parcela != null ? c.Siembra.Parcela.Nombre : "",
                CultivoId = c.Siembra != null ? c.Siembra.CultivoId : Guid.Empty,
                CultivoNombre = c.Siembra != null && c.Siembra.Cultivo != null ? c.Siembra.Cultivo.Nombre : "",
                FechaInicioSiembra = c.Siembra != null ? c.Siembra.FechaInicio : default,
                FechaEstimadaCosecha = c.Siembra != null ? c.Siembra.FechaEstimadaCosecha : default,
                Fecha = c.Fecha,
                EstadoSiembra = c.Siembra != null && c.Siembra.Estado != null ? c.Siembra.Estado.Nombre : "",
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CosechaResponse?> GetByIdAsync(Guid id)
    {
        var cosecha = await _context.Cosechas
            .Include(c => c.Siembra)
                .ThenInclude(s => s!.Parcela)
            .Include(c => c.Siembra)
                .ThenInclude(s => s!.Cultivo)
            .Include(c => c.Siembra)
                .ThenInclude(s => s!.Estado)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cosecha == null)
            return null;

        return MapToResponse(cosecha);
    }

    public async Task<CosechaResponse> CreateAsync(CreateCosechaRequest request)
    {
        var siembra = await _context.Siembras
            .Include(s => s.Parcela)
            .Include(s => s.Cultivo)
            .Include(s => s.Estado)
            .FirstOrDefaultAsync(s => s.Id == request.SiembraId);

        if (siembra == null)
            throw new Exception("La siembra seleccionada no existe.");

        if (siembra.EstadoId != EstadoActiva)
            throw new Exception("Solo se puede registrar cosecha en una siembra activa.");

        var yaTieneCosecha = await _context.Cosechas
            .AnyAsync(c => c.SiembraId == request.SiembraId);

        if (yaTieneCosecha)
            throw new Exception("Esta siembra ya tiene una cosecha registrada.");

        if (request.Fecha < siembra.FechaEstimadaCosecha)
            throw new Exception("La fecha de cosecha debe ser igual o posterior a la fecha estimada de cosecha.");

        var cosecha = new Cosecha
        {
            Id = Guid.NewGuid(),
            SiembraId = request.SiembraId,
            Fecha = request.Fecha,
            CreatedAt = DateTime.UtcNow
        };

        siembra.EstadoId = EstadoCosechada;

        _context.Cosechas.Add(cosecha);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(cosecha.Id)
            ?? throw new Exception("Error al registrar la cosecha.");
    }

    public async Task<CosechaResponse?> UpdateAsync(Guid id, UpdateCosechaRequest request)
    {
        var cosecha = await _context.Cosechas
            .Include(c => c.Siembra)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cosecha == null)
            return null;

        if (cosecha.Siembra == null)
            throw new Exception("La cosecha no tiene una siembra asociada.");

        if (request.Fecha < cosecha.Siembra.FechaEstimadaCosecha)
            throw new Exception("La fecha de cosecha debe ser igual o posterior a la fecha estimada de cosecha.");

        cosecha.Fecha = request.Fecha;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(cosecha.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var cosecha = await _context.Cosechas
            .Include(c => c.ProductosCosecha)
            .Include(c => c.Siembra)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cosecha == null)
            return false;

        if (cosecha.ProductosCosecha.Any())
            throw new Exception("No se puede eliminar la cosecha porque tiene productos cosechados asociados.");

        if (cosecha.Siembra != null)
            cosecha.Siembra.EstadoId = EstadoActiva;

        _context.Cosechas.Remove(cosecha);
        await _context.SaveChangesAsync();

        return true;
    }

    private static CosechaResponse MapToResponse(Cosecha cosecha)
    {
        return new CosechaResponse
        {
            Id = cosecha.Id,
            SiembraId = cosecha.SiembraId,
            ParcelaId = cosecha.Siembra?.ParcelaId ?? Guid.Empty,
            ParcelaNombre = cosecha.Siembra?.Parcela?.Nombre ?? "",
            CultivoId = cosecha.Siembra?.CultivoId ?? Guid.Empty,
            CultivoNombre = cosecha.Siembra?.Cultivo?.Nombre ?? "",
            FechaInicioSiembra = cosecha.Siembra?.FechaInicio ?? default,
            FechaEstimadaCosecha = cosecha.Siembra?.FechaEstimadaCosecha ?? default,
            Fecha = cosecha.Fecha,
            EstadoSiembra = cosecha.Siembra?.Estado?.Nombre ?? "",
            CreatedAt = cosecha.CreatedAt
        };
    }
}