namespace AgroGestion.Application.DTOs.Reportes;

public class DashboardResponse
{
    public int TotalParcelas { get; set; }
    public int TotalCultivos { get; set; }
    public int SiembrasActivas { get; set; }
    public int TotalCosechas { get; set; }
    public int TotalVentas { get; set; }
    public decimal IngresosTotales { get; set; }
    public int ProductosConStock { get; set; }
}