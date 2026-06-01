namespace AgroGestion.Application.DTOs.Parcelas;

public class UpdateParcelaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public decimal SuperficieHa { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
}