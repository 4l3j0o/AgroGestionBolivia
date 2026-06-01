namespace AgroGestion.Domain.Entities;

public class Siembra
{
    public Guid Id { get; set; }
    public Guid ParcelaId { get; set; }
    public Guid CultivoId { get; set; }
    public Guid UsuarioId { get; set; }

    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaEstimadaCosecha { get; set; }

    public int EstadoId { get; set; }
    public string? MotivoCancelacion { get; set; }
    public DateTime CreatedAt { get; set; }

    public Parcela? Parcela { get; set; }
    public Cultivo? Cultivo { get; set; }
    public Usuario? Usuario { get; set; }
    public EstadoSiembra? Estado { get; set; }

    public ICollection<Riego> Riegos { get; set; } = new List<Riego>();

    public Cosecha? Cosecha { get; set; }
}