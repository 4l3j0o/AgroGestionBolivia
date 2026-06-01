namespace AgroGestion.Application.DTOs.ProductosCosecha;

public class ProductoCosechaResponse
{
    public Guid Id { get; set; }

    public Guid CosechaId { get; set; }
    public Guid SiembraId { get; set; }

    public string CultivoNombre { get; set; } = string.Empty;

    public int UnidadMedidaId { get; set; }
    public string UnidadMedidaNombre { get; set; } = string.Empty;
    public string UnidadMedidaAbreviatura { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }
    public decimal CantidadVendida { get; set; }
    public decimal StockDisponible { get; set; }

    public decimal CantidadKg { get; set; }
    public decimal CantidadVendidaKg { get; set; }
    public decimal StockDisponibleKg { get; set; }

    public string? Descripcion { get; set; }
    public DateTime CreatedAt { get; set; }
}