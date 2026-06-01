namespace AgroGestion.Application.DTOs.Reportes;

public class HistorialParcelaResponse
{
    public Guid ParcelaId { get; set; }
    public string ParcelaNombre { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public decimal SuperficieHa { get; set; }

    public List<HistorialSiembraItem> Siembras { get; set; } = new();
}

public class HistorialSiembraItem
{
    public Guid SiembraId { get; set; }
    public string CultivoNombre { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaEstimadaCosecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? MotivoCancelacion { get; set; }

    public int TotalRiegos { get; set; }
    public DateOnly? FechaCosecha { get; set; }
    public decimal CantidadCosechada { get; set; }
}