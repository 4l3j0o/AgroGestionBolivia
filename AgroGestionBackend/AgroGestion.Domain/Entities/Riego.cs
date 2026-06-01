namespace AgroGestion.Domain.Entities;

public class Riego
{
    public Guid Id { get; set; }
    public Guid SiembraId { get; set; }

    public DateOnly Fecha { get; set; }
    public int DuracionMinutos { get; set; }

    public int MetodoId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Siembra? Siembra { get; set; }
    public MetodoRiego? Metodo { get; set; }
}