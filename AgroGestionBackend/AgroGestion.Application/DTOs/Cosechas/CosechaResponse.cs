namespace AgroGestion.Application.DTOs.Cosechas;

public class CosechaResponse
{
    public Guid Id { get; set; }

    public Guid SiembraId { get; set; }

    public Guid ParcelaId { get; set; }
    public string ParcelaNombre { get; set; } = string.Empty;

    public Guid CultivoId { get; set; }
    public string CultivoNombre { get; set; } = string.Empty;

    public DateOnly FechaInicioSiembra { get; set; }
    public DateOnly FechaEstimadaCosecha { get; set; }
    public DateOnly Fecha { get; set; }

    public string EstadoSiembra { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}