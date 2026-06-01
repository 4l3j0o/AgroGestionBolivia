using AgroGestion.Application.DTOs.Siembras;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class SiembraService : ISiembraService
{
    private readonly AppDbContext _context;

    private const int EstadoActiva = 1;
    private const int EstadoCosechada = 2;
    private const int EstadoCancelada = 3;

    public SiembraService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SiembraResponse>> GetAllAsync()
    {
        return await _context.Siembras
            .Include(s => s.Parcela)
            .Include(s => s.Cultivo)
            .Include(s => s.Usuario)
            .Include(s => s.Estado)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new SiembraResponse
            {
                Id = s.Id,
                ParcelaId = s.ParcelaId,
                ParcelaNombre = s.Parcela != null ? s.Parcela.Nombre : "",
                CultivoId = s.CultivoId,
                CultivoNombre = s.Cultivo != null ? s.Cultivo.Nombre : "",
                UsuarioId = s.UsuarioId,
                UsuarioNombre = s.Usuario != null ? s.Usuario.Nombre : "",
                FechaInicio = s.FechaInicio,
                FechaEstimadaCosecha = s.FechaEstimadaCosecha,
                EstadoId = s.EstadoId,
                EstadoNombre = s.Estado != null ? s.Estado.Nombre : "",
                MotivoCancelacion = s.MotivoCancelacion,
                CreatedAt = s.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<SiembraResponse?> GetByIdAsync(Guid id)
    {
        var siembra = await _context.Siembras
            .Include(s => s.Parcela)
            .Include(s => s.Cultivo)
            .Include(s => s.Usuario)
            .Include(s => s.Estado)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (siembra == null)
            return null;

        return MapToResponse(siembra);
    }

    public async Task<SiembraResponse> CreateAsync(CreateSiembraRequest request, Guid usuarioId)
    {
        var parcela = await _context.Parcelas.FindAsync(request.ParcelaId);

        if (parcela == null)
            throw new Exception("La parcela seleccionada no existe.");

        var cultivo = await _context.Cultivos.FindAsync(request.CultivoId);

        if (cultivo == null)
            throw new Exception("El cultivo seleccionado no existe.");

        var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);

        if (!usuarioExiste)
            throw new Exception("El usuario responsable no existe.");

        var parcelaOcupada = await _context.Siembras
            .AnyAsync(s => s.ParcelaId == request.ParcelaId && s.EstadoId == EstadoActiva);

        if (parcelaOcupada)
            throw new Exception("No se puede registrar la siembra porque la parcela ya tiene una siembra activa.");

        var siembra = new Siembra
        {
            Id = Guid.NewGuid(),
            ParcelaId = request.ParcelaId,
            CultivoId = request.CultivoId,
            UsuarioId = usuarioId,
            FechaInicio = request.FechaInicio,
            FechaEstimadaCosecha = request.FechaInicio.AddDays(cultivo.DiasEstimadosCosecha),
            EstadoId = EstadoActiva,
            MotivoCancelacion = null,
            CreatedAt = DateTime.UtcNow
        };

        _context.Siembras.Add(siembra);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(siembra.Id)
            ?? throw new Exception("Error al crear la siembra.");
    }

    public async Task<SiembraResponse?> UpdateAsync(Guid id, UpdateSiembraRequest request)
    {
        var siembra = await _context.Siembras.FindAsync(id);

        if (siembra == null)
            return null;

        if (siembra.EstadoId != EstadoActiva)
            throw new Exception("Solo se pueden editar siembras activas.");

        var parcela = await _context.Parcelas.FindAsync(request.ParcelaId);

        if (parcela == null)
            throw new Exception("La parcela seleccionada no existe.");

        var cultivo = await _context.Cultivos.FindAsync(request.CultivoId);

        if (cultivo == null)
            throw new Exception("El cultivo seleccionado no existe.");

        var parcelaOcupadaPorOtraSiembra = await _context.Siembras
            .AnyAsync(s => s.Id != id &&
                           s.ParcelaId == request.ParcelaId &&
                           s.EstadoId == EstadoActiva);

        if (parcelaOcupadaPorOtraSiembra)
            throw new Exception("La parcela seleccionada ya tiene otra siembra activa.");

        siembra.ParcelaId = request.ParcelaId;
        siembra.CultivoId = request.CultivoId;
        siembra.FechaInicio = request.FechaInicio;
        siembra.FechaEstimadaCosecha = request.FechaInicio.AddDays(cultivo.DiasEstimadosCosecha);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(siembra.Id);
    }

    public async Task<SiembraResponse?> CancelAsync(Guid id, CancelSiembraRequest request)
    {
        var siembra = await _context.Siembras.FindAsync(id);

        if (siembra == null)
            return null;

        if (siembra.EstadoId != EstadoActiva)
            throw new Exception("Solo se pueden cancelar siembras activas.");

        siembra.EstadoId = EstadoCancelada;
        siembra.MotivoCancelacion = request.MotivoCancelacion;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(siembra.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var siembra = await _context.Siembras.FindAsync(id);

        if (siembra == null)
            return false;

        var tieneRiegos = await _context.Riegos.AnyAsync(r => r.SiembraId == id);
        var tieneCosecha = await _context.Cosechas.AnyAsync(c => c.SiembraId == id);

        if (tieneRiegos || tieneCosecha)
            throw new Exception("No se puede eliminar la siembra porque tiene riegos o cosecha asociados.");

        _context.Siembras.Remove(siembra);
        await _context.SaveChangesAsync();

        return true;
    }

    private static SiembraResponse MapToResponse(Siembra siembra)
    {
        return new SiembraResponse
        {
            Id = siembra.Id,
            ParcelaId = siembra.ParcelaId,
            ParcelaNombre = siembra.Parcela != null ? siembra.Parcela.Nombre : "",
            CultivoId = siembra.CultivoId,
            CultivoNombre = siembra.Cultivo != null ? siembra.Cultivo.Nombre : "",
            UsuarioId = siembra.UsuarioId,
            UsuarioNombre = siembra.Usuario != null ? siembra.Usuario.Nombre : "",
            FechaInicio = siembra.FechaInicio,
            FechaEstimadaCosecha = siembra.FechaEstimadaCosecha,
            EstadoId = siembra.EstadoId,
            EstadoNombre = siembra.Estado != null ? siembra.Estado.Nombre : "",
            MotivoCancelacion = siembra.MotivoCancelacion,
            CreatedAt = siembra.CreatedAt
        };
    }
}