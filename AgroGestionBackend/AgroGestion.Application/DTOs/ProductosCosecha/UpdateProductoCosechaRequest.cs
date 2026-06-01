namespace AgroGestion.Application.DTOs.ProductosCosecha;

public class UpdateProductoCosechaRequest
{
    public int UnidadMedidaId { get; set; }
    public decimal Cantidad { get; set; }
    public string? Descripcion { get; set; }
}