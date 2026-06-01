namespace AgroGestion.Application.DTOs.Cultivos;

public class UpdateCultivoRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int DiasEstimadosCosecha { get; set; }
}