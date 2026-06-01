namespace AgroGestion.Domain.Entities;

public class EstadoSiembra
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Siembra> Siembras { get; set; } = new List<Siembra>();
}