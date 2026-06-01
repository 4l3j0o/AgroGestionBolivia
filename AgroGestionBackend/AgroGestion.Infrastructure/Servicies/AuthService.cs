using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgroGestion.Application.DTOs.Auth;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AgroGestion.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new Exception("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Correo))
            throw new Exception("El correo es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new Exception("La contraseña es obligatoria.");

        var existeCorreo = await _context.Usuarios
            .AnyAsync(u => u.Correo.ToLower() == request.Correo.ToLower());

        if (existeCorreo)
            throw new Exception("El correo ya está registrado.");

        var rol = await _context.Roles.FindAsync(request.RolId);

        if (rol == null)
            throw new Exception("El rol seleccionado no existe.");

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nombre = request.Nombre,
            Correo = request.Correo,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            RolId = request.RolId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return new AuthResponse
        {
            UsuarioId = usuario.Id,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            Rol = rol.Nombre,
            Token = GenerateToken(usuario, rol.Nombre)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == request.Correo.ToLower());

        if (usuario == null)
            throw new Exception("Correo o contraseña incorrectos.");

        var passwordValido = BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash);

        if (!passwordValido)
            throw new Exception("Correo o contraseña incorrectos.");

        return new AuthResponse
        {
            UsuarioId = usuario.Id,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            Rol = usuario.Rol?.Nombre ?? "",
            Token = GenerateToken(usuario, usuario.Rol?.Nombre ?? "")
        };
    }

    private string GenerateToken(Usuario usuario, string rol)
    {
        var key = _configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(key))
            throw new Exception("No se configuró la clave JWT.");

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, rol)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_configuration["Jwt:DurationInMinutes"])
            ),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}