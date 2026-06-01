namespace AgroGestion.Application.DTOs.Riegos;

public class RiegoResponse
{
    public Guid Id { get; set; }

    public Guid SiembraId { get; set; }
    public string ParcelaNombre { get; set; } = string.Empty;
    public string CultivoNombre { get; set; } = string.Empty;

    public DateOnly Fecha { get; set; }
    public int DuracionMinutos { get; set; }

    public int MetodoId { get; set; }
    public string MetodoNombre { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}