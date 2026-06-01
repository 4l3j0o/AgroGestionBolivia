namespace AgroGestion.Application.DTOs.Parcelas;

public class ParcelaResponse
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal SuperficieHa { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}