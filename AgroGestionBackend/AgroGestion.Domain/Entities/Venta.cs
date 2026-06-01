namespace AgroGestion.Domain.Entities;

public class Venta
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }

    public string Comprador { get; set; } = string.Empty;
    public DateOnly Fecha { get; set; }
    public decimal TotalVenta { get; set; }
    public DateTime CreatedAt { get; set; }

    public Usuario? Usuario { get; set; }

    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}