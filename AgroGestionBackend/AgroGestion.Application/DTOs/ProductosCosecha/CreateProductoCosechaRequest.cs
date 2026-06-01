namespace AgroGestion.Application.DTOs.ProductosCosecha;

public class CreateProductoCosechaRequest
{
    public Guid CosechaId { get; set; }
    public int UnidadMedidaId { get; set; }
    public decimal Cantidad { get; set; }
    public string? Descripcion { get; set; }
}