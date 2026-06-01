namespace AgroGestion.Domain.Entities;

public class Parcela
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal SuperficieHa { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Usuario? Usuario { get; set; }

    public ICollection<Siembra> Siembras { get; set; } = new List<Siembra>();
}