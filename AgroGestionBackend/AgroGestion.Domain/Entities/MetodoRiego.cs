namespace AgroGestion.Domain.Entities;

public class MetodoRiego
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Riego> Riegos { get; set; } = new List<Riego>();
}