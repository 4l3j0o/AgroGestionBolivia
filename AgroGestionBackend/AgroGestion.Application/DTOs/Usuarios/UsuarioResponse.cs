namespace AgroGestion.Application.DTOs.Usuarios;

public class UsuarioResponse
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int RolId { get; set; }
    public string RolNombre { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}