namespace AgroGestion.Domain.Entities;

public class DetalleVenta
{
    public Guid Id { get; set; }
    public Guid VentaId { get; set; }
    public Guid ProductoCosechaId { get; set; }

    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public DateTime CreatedAt { get; set; }

    public Venta? Venta { get; set; }
    public ProductoCosecha? ProductoCosecha { get; set; }
}