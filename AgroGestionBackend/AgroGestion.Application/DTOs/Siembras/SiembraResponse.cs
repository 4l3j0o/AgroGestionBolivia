namespace AgroGestion.Application.DTOs.Siembras;

public class SiembraResponse
{
    public Guid Id { get; set; }

    public Guid ParcelaId { get; set; }
    public string ParcelaNombre { get; set; } = string.Empty;

    public Guid CultivoId { get; set; }
    public string CultivoNombre { get; set; } = string.Empty;

    public Guid UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaEstimadaCosecha { get; set; }

    public int EstadoId { get; set; }
    public string EstadoNombre { get; set; } = string.Empty;

    public string? MotivoCancelacion { get; set; }
    public DateTime CreatedAt { get; set; }
}