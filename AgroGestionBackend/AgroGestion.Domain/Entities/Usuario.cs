namespace AgroGestion.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int RolId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Rol? Rol { get; set; }

    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
    public ICollection<Siembra> Siembras { get; set; } = new List<Siembra>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}