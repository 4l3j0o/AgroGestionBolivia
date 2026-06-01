using AgroGestion.Application.DTOs.Parcelas;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class ParcelaService : IParcelaService
{
    private readonly AppDbContext _context;

    public ParcelaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ParcelaResponse>> GetAllAsync()
    {
        return await _context.Parcelas
            .Include(p => p.Usuario)
            .Select(p => new ParcelaResponse
            {
                Id = p.Id,
                UsuarioId = p.UsuarioId,
                UsuarioNombre = p.Usuario != null ? p.Usuario.Nombre : "",
                Nombre = p.Nombre,
                SuperficieHa = p.SuperficieHa,
                Ubicacion = p.Ubicacion,
                CreatedAt = p.CreatedAt,
                Estado = _context.Siembras.Any(s => s.ParcelaId == p.Id && s.EstadoId == 1)
                    ? "Ocupada"
                    : "Disponible"
            })
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<ParcelaResponse?> GetByIdAsync(Guid id)
    {
        var parcela = await _context.Parcelas
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (parcela == null)
            return null;

        var ocupada = await _context.Siembras
            .AnyAsync(s => s.ParcelaId == id && s.EstadoId == 1);

        return new ParcelaResponse
        {
            Id = parcela.Id,
            UsuarioId = parcela.UsuarioId,
            UsuarioNombre = parcela.Usuario != null ? parcela.Usuario.Nombre : "",
            Nombre = parcela.Nombre,
            SuperficieHa = parcela.SuperficieHa,
            Ubicacion = parcela.Ubicacion,
            CreatedAt = parcela.CreatedAt,
            Estado = ocupada ? "Ocupada" : "Disponible"
        };
    }

    public async Task<ParcelaResponse> CreateAsync(CreateParcelaRequest request, Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new Exception("El nombre de la parcela es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Ubicacion))
            throw new Exception("La ubicación de la parcela es obligatoria.");

        if (request.SuperficieHa <= 0)
            throw new Exception("La superficie debe ser mayor a cero.");

        var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);

        if (!usuarioExiste)
            throw new Exception("El usuario responsable no existe.");

        var parcela = new Parcela
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Nombre = request.Nombre.Trim(),
            SuperficieHa = request.SuperficieHa,
            Ubicacion = request.Ubicacion.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Parcelas.Add(parcela);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(parcela.Id)
            ?? throw new Exception("Error al crear la parcela.");
    }

    public async Task<ParcelaResponse?> UpdateAsync(Guid id, UpdateParcelaRequest request)
    {
        var parcela = await _context.Parcelas.FindAsync(id);

        if (parcela == null)
            return null;

        var tieneSiembraActiva = await _context.Siembras
            .AnyAsync(s => s.ParcelaId == id && s.EstadoId == 1);

        if (tieneSiembraActiva)
            throw new Exception("No se puede editar la parcela porque tiene una siembra activa.");

        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new Exception("El nombre de la parcela es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Ubicacion))
            throw new Exception("La ubicación de la parcela es obligatoria.");

        if (request.SuperficieHa <= 0)
            throw new Exception("La superficie debe ser mayor a cero.");

        parcela.Nombre = request.Nombre.Trim();
        parcela.SuperficieHa = request.SuperficieHa;
        parcela.Ubicacion = request.Ubicacion.Trim();

        await _context.SaveChangesAsync();

        return await GetByIdAsync(parcela.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var parcela = await _context.Parcelas.FindAsync(id);

        if (parcela == null)
            return false;

        var tieneHistorialSiembras = await _context.Siembras
            .AnyAsync(s => s.ParcelaId == id);

        if (tieneHistorialSiembras)
            throw new Exception("No se puede eliminar la parcela porque tiene historial de siembras.");

        _context.Parcelas.Remove(parcela);
        await _context.SaveChangesAsync();

        return true;
    }
}