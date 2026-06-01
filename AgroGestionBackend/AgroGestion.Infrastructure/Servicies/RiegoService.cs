using AgroGestion.Application.DTOs.Riegos;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class RiegoService : IRiegoService
{
    private readonly AppDbContext _context;
    private const int EstadoActiva = 1;

    public RiegoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RiegoResponse>> GetAllAsync()
    {
        return await _context.Riegos
            .Include(r => r.Siembra)
                .ThenInclude(s => s!.Parcela)
            .Include(r => r.Siembra)
                .ThenInclude(s => s!.Cultivo)
            .Include(r => r.Metodo)
            .OrderByDescending(r => r.Fecha)
            .Select(r => new RiegoResponse
            {
                Id = r.Id,
                SiembraId = r.SiembraId,
                ParcelaNombre = r.Siembra != null && r.Siembra.Parcela != null ? r.Siembra.Parcela.Nombre : "",
                CultivoNombre = r.Siembra != null && r.Siembra.Cultivo != null ? r.Siembra.Cultivo.Nombre : "",
                Fecha = r.Fecha,
                DuracionMinutos = r.DuracionMinutos,
                MetodoId = r.MetodoId,
                MetodoNombre = r.Metodo != null ? r.Metodo.Nombre : "",
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<List<RiegoResponse>> GetBySiembraAsync(Guid siembraId)
    {
        return await _context.Riegos
            .Include(r => r.Siembra)
                .ThenInclude(s => s!.Parcela)
            .Include(r => r.Siembra)
                .ThenInclude(s => s!.Cultivo)
            .Include(r => r.Metodo)
            .Where(r => r.SiembraId == siembraId)
            .OrderByDescending(r => r.Fecha)
            .Select(r => new RiegoResponse
            {
                Id = r.Id,
                SiembraId = r.SiembraId,
                ParcelaNombre = r.Siembra != null && r.Siembra.Parcela != null ? r.Siembra.Parcela.Nombre : "",
                CultivoNombre = r.Siembra != null && r.Siembra.Cultivo != null ? r.Siembra.Cultivo.Nombre : "",
                Fecha = r.Fecha,
                DuracionMinutos = r.DuracionMinutos,
                MetodoId = r.MetodoId,
                MetodoNombre = r.Metodo != null ? r.Metodo.Nombre : "",
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<RiegoResponse?> GetByIdAsync(Guid id)
    {
        var riego = await _context.Riegos
            .Include(r => r.Siembra)
                .ThenInclude(s => s!.Parcela)
            .Include(r => r.Siembra)
                .ThenInclude(s => s!.Cultivo)
            .Include(r => r.Metodo)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (riego == null)
            return null;

        return MapToResponse(riego);
    }

    public async Task<RiegoResponse> CreateAsync(CreateRiegoRequest request)
    {
        var siembra = await _context.Siembras.FindAsync(request.SiembraId);

        if (siembra == null)
            throw new Exception("La siembra seleccionada no existe.");

        if (siembra.EstadoId != EstadoActiva)
            throw new Exception("Solo se puede registrar riego en una siembra activa.");

        var metodoExiste = await _context.MetodosRiego.AnyAsync(m => m.Id == request.MetodoId);

        if (!metodoExiste)
            throw new Exception("El método de riego seleccionado no existe.");

        if (request.Fecha > DateOnly.FromDateTime(DateTime.Today))
            throw new Exception("La fecha de riego no puede ser futura.");

        if (request.DuracionMinutos <= 0)
            throw new Exception("La duración del riego debe ser mayor a cero.");

        var riego = new Riego
        {
            Id = Guid.NewGuid(),
            SiembraId = request.SiembraId,
            Fecha = request.Fecha,
            DuracionMinutos = request.DuracionMinutos,
            MetodoId = request.MetodoId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Riegos.Add(riego);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(riego.Id)
            ?? throw new Exception("Error al crear el riego.");
    }

    public async Task<RiegoResponse?> UpdateAsync(Guid id, UpdateRiegoRequest request)
    {
        var riego = await _context.Riegos
            .Include(r => r.Siembra)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (riego == null)
            return null;

        if (riego.Siembra == null || riego.Siembra.EstadoId != EstadoActiva)
            throw new Exception("Solo se pueden editar riegos de siembras activas.");

        var metodoExiste = await _context.MetodosRiego.AnyAsync(m => m.Id == request.MetodoId);

        if (!metodoExiste)
            throw new Exception("El método de riego seleccionado no existe.");

        if (request.Fecha > DateOnly.FromDateTime(DateTime.Today))
            throw new Exception("La fecha de riego no puede ser futura.");

        if (request.DuracionMinutos <= 0)
            throw new Exception("La duración del riego debe ser mayor a cero.");

        riego.Fecha = request.Fecha;
        riego.DuracionMinutos = request.DuracionMinutos;
        riego.MetodoId = request.MetodoId;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(riego.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var riego = await _context.Riegos
            .Include(r => r.Siembra)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (riego == null)
            return false;

        if (riego.Siembra == null || riego.Siembra.EstadoId != EstadoActiva)
            throw new Exception("Solo se pueden eliminar riegos de siembras activas.");

        _context.Riegos.Remove(riego);
        await _context.SaveChangesAsync();

        return true;
    }

    private static RiegoResponse MapToResponse(Riego riego)
    {
        return new RiegoResponse
        {
            Id = riego.Id,
            SiembraId = riego.SiembraId,
            ParcelaNombre = riego.Siembra?.Parcela?.Nombre ?? "",
            CultivoNombre = riego.Siembra?.Cultivo?.Nombre ?? "",
            Fecha = riego.Fecha,
            DuracionMinutos = riego.DuracionMinutos,
            MetodoId = riego.MetodoId,
            MetodoNombre = riego.Metodo?.Nombre ?? "",
            CreatedAt = riego.CreatedAt
        };
    }
}