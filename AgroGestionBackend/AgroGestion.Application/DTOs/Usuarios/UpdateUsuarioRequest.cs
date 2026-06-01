namespace AgroGestion.Application.DTOs.Usuarios;

public class UpdateUsuarioRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int RolId { get; set; }
}