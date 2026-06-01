using AgroGestion.Application.DTOs.Usuarios;
using AgroGestion.Application.Interfaces;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;

    public UsuarioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UsuarioResponse>> GetAllAsync()
    {
        return await _context.Usuarios
            .Include(u => u.Rol)
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioResponse
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Correo = u.Correo,
                RolId = u.RolId,
                RolNombre = u.Rol != null ? u.Rol.Nombre : "",
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<UsuarioResponse?> GetByIdAsync(Guid id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario == null)
            return null;

        return new UsuarioResponse
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            RolId = usuario.RolId,
            RolNombre = usuario.Rol != null ? usuario.Rol.Nombre : "",
            CreatedAt = usuario.CreatedAt
        };
    }

    public async Task<List<UsuarioResponse>> SearchAsync(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return await GetAllAsync();

        texto = texto.ToLower();

        return await _context.Usuarios
            .Include(u => u.Rol)
            .Where(u => u.Nombre.ToLower().Contains(texto) ||
                        u.Correo.ToLower().Contains(texto))
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioResponse
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Correo = u.Correo,
                RolId = u.RolId,
                RolNombre = u.Rol != null ? u.Rol.Nombre : "",
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<UsuarioResponse?> UpdateAsync(Guid id, UpdateUsuarioRequest request)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return null;

        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new Exception("El nombre del usuario es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Correo))
            throw new Exception("El correo del usuario es obligatorio.");

        var rolExiste = await _context.Roles.AnyAsync(r => r.Id == request.RolId);

        if (!rolExiste)
            throw new Exception("El rol seleccionado no existe.");

        var correoDuplicado = await _context.Usuarios
            .AnyAsync(u => u.Id != id && u.Correo.ToLower() == request.Correo.ToLower());

        if (correoDuplicado)
            throw new Exception("Ya existe otro usuario con ese correo.");

        usuario.Nombre = request.Nombre.Trim();
        usuario.Correo = request.Correo.Trim();
        usuario.RolId = request.RolId;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(usuario.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return false;

        var tieneParcelas = await _context.Parcelas.AnyAsync(p => p.UsuarioId == id);
        var tieneSiembras = await _context.Siembras.AnyAsync(s => s.UsuarioId == id);
        var tieneVentas = await _context.Ventas.AnyAsync(v => v.UsuarioId == id);

        if (tieneParcelas || tieneSiembras || tieneVentas)
            throw new Exception("No se puede eliminar el usuario porque tiene registros asociados.");

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return true;
    }
}