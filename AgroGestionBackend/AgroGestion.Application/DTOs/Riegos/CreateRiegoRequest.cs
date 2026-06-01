namespace AgroGestion.Application.DTOs.Riegos;

public class CreateRiegoRequest
{
    public Guid SiembraId { get; set; }
    public DateOnly Fecha { get; set; }
    public int DuracionMinutos { get; set; }
    public int MetodoId { get; set; }
}