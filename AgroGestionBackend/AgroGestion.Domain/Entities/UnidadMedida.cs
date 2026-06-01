namespace AgroGestion.Domain.Entities;

public class UnidadMedida
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Abreviatura { get; set; } = string.Empty;

    public ICollection<ProductoCosecha> ProductosCosecha { get; set; } = new List<ProductoCosecha>();
}