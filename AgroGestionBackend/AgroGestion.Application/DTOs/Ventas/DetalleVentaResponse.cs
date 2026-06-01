namespace AgroGestion.Application.DTOs.Ventas;

public class DetalleVentaResponse
{
    public Guid Id { get; set; }
    public Guid ProductoCosechaId { get; set; }
    public string ProductoDescripcion { get; set; } = string.Empty;
    public string CultivoNombre { get; set; } = string.Empty;

    public int UnidadMedidaId { get; set; }
    public string UnidadMedidaNombre { get; set; } = string.Empty;
    public string UnidadMedidaAbreviatura { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}