namespace AgroGestion.Domain.Entities;

public class ProductoCosecha
{
    public Guid Id { get; set; }
    public Guid CosechaId { get; set; }

    public int UnidadMedidaId { get; set; }
    public decimal Cantidad { get; set; }
    public string? Descripcion { get; set; }
    public DateTime CreatedAt { get; set; }

    public Cosecha? Cosecha { get; set; }
    public UnidadMedida? UnidadMedida { get; set; }

    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}