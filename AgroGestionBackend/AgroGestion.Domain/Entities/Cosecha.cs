namespace AgroGestion.Domain.Entities;

public class Cosecha
{
    public Guid Id { get; set; }
    public Guid SiembraId { get; set; }

    public DateOnly Fecha { get; set; }
    public DateTime CreatedAt { get; set; }

    public Siembra? Siembra { get; set; }

    public ICollection<ProductoCosecha> ProductosCosecha { get; set; } = new List<ProductoCosecha>();
}