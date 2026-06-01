namespace AgroGestion.Application.DTOs.Ventas;

public class CreateDetalleVentaRequest
{
    public Guid ProductoCosechaId { get; set; }
    public int UnidadMedidaId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}