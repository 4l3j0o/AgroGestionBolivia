namespace AgroGestion.Application.DTOs.Reportes;

public class VentasPorCultivoResponse
{
    public Guid CultivoId { get; set; }
    public string CultivoNombre { get; set; } = string.Empty;
    public decimal CantidadVendida { get; set; }
    public decimal IngresoTotal { get; set; }
}