namespace AgroGestion.Domain.Entities;

public class Cultivo
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int DiasEstimadosCosecha { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Siembra> Siembras { get; set; } = new List<Siembra>();
}