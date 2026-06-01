namespace AgroGestion.Application.DTOs.Ventas;

public class UpdateVentaRequest
{
    public string Comprador { get; set; } = string.Empty;
    public DateOnly Fecha { get; set; }
    public List<CreateDetalleVentaRequest> Detalles { get; set; } = new();
}