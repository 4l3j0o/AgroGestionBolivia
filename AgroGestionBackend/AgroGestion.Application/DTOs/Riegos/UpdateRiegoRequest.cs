namespace AgroGestion.Application.DTOs.Riegos;

public class UpdateRiegoRequest
{
    public DateOnly Fecha { get; set; }
    public int DuracionMinutos { get; set; }
    public int MetodoId { get; set; }
}