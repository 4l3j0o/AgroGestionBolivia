namespace AgroGestion.Application.DTOs.Siembras;

public class CreateSiembraRequest
{
    public Guid ParcelaId { get; set; }
    public Guid CultivoId { get; set; }
    public DateOnly FechaInicio { get; set; }
}