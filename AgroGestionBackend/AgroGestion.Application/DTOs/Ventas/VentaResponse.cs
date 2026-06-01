namespace AgroGestion.Application.DTOs.Ventas;

public class VentaResponse
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Comprador { get; set; } = string.Empty;
    public DateOnly Fecha { get; set; }
    public decimal TotalVenta { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<DetalleVentaResponse> Detalles { get; set; } = new();
}