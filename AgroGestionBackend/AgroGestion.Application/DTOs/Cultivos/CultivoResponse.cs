namespace AgroGestion.Application.DTOs.Cultivos;

public class CultivoResponse
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int DiasEstimadosCosecha { get; set; }
    public DateTime CreatedAt { get; set; }
}