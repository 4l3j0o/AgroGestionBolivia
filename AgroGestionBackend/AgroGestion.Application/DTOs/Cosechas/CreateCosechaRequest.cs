namespace AgroGestion.Application.DTOs.Cosechas;

public class CreateCosechaRequest
{
    public Guid SiembraId { get; set; }
    public DateOnly Fecha { get; set; }
}