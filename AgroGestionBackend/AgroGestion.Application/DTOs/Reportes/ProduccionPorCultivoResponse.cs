namespace AgroGestion.Application.DTOs.Reportes;

public class ProduccionPorCultivoResponse
{
    public Guid CultivoId { get; set; }
    public string CultivoNombre { get; set; } = string.Empty;
    public decimal CantidadTotal { get; set; }
}