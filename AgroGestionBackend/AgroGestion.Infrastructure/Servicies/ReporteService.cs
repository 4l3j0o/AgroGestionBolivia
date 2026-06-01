using AgroGestion.Application.DTOs.Reportes;
using AgroGestion.Application.Interfaces;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class ReporteService : IReporteService
{
    private readonly AppDbContext _context;

    private const int EstadoActiva = 1;

    public ReporteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardResponse> GetDashboardAsync()
    {
        var productos = await _context.ProductosCosecha
            .Include(p => p.DetallesVenta)
            .ToListAsync();

        return new DashboardResponse
        {
            TotalParcelas = await _context.Parcelas.CountAsync(),
            TotalCultivos = await _context.Cultivos.CountAsync(),
            SiembrasActivas = await _context.Siembras.CountAsync(s => s.EstadoId == EstadoActiva),
            TotalCosechas = await _context.Cosechas.CountAsync(),
            TotalVentas = await _context.Ventas.CountAsync(),
            IngresosTotales = await _context.Ventas.SumAsync(v => v.TotalVenta),
            ProductosConStock = productos.Count(p => p.Cantidad - p.DetallesVenta.Sum(d => d.Cantidad) > 0)
        };
    }

    public async Task<List<ProduccionPorCultivoResponse>> GetProduccionPorCultivoAsync()
    {
        return await _context.ProductosCosecha
            .Include(p => p.Cosecha)
                .ThenInclude(c => c!.Siembra)
                    .ThenInclude(s => s!.Cultivo)
            .GroupBy(p => new
            {
                CultivoId = p.Cosecha!.Siembra!.CultivoId,
                CultivoNombre = p.Cosecha.Siembra.Cultivo!.Nombre
            })
            .Select(g => new ProduccionPorCultivoResponse
            {
                CultivoId = g.Key.CultivoId,
                CultivoNombre = g.Key.CultivoNombre,
                CantidadTotal = g.Sum(p => p.Cantidad)
            })
            .OrderByDescending(x => x.CantidadTotal)
            .ToListAsync();
    }

    public async Task<List<VentasPorCultivoResponse>> GetVentasPorCultivoAsync()
    {
        return await _context.DetallesVenta
            .Include(d => d.ProductoCosecha)
                .ThenInclude(p => p!.Cosecha)
                    .ThenInclude(c => c!.Siembra)
                        .ThenInclude(s => s!.Cultivo)
            .GroupBy(d => new
            {
                CultivoId = d.ProductoCosecha!.Cosecha!.Siembra!.CultivoId,
                CultivoNombre = d.ProductoCosecha.Cosecha.Siembra.Cultivo!.Nombre
            })
            .Select(g => new VentasPorCultivoResponse
            {
                CultivoId = g.Key.CultivoId,
                CultivoNombre = g.Key.CultivoNombre,
                CantidadVendida = g.Sum(d => d.Cantidad),
                IngresoTotal = g.Sum(d => d.Subtotal)
            })
            .OrderByDescending(x => x.IngresoTotal)
            .ToListAsync();
    }

    public async Task<HistorialParcelaResponse?> GetHistorialParcelaAsync(Guid parcelaId)
    {
        var parcela = await _context.Parcelas
            .Include(p => p.Siembras)
                .ThenInclude(s => s.Cultivo)
            .Include(p => p.Siembras)
                .ThenInclude(s => s.Estado)
            .Include(p => p.Siembras)
                .ThenInclude(s => s.Riegos)
            .Include(p => p.Siembras)
                .ThenInclude(s => s.Cosecha)
                    .ThenInclude(c => c!.ProductosCosecha)
            .FirstOrDefaultAsync(p => p.Id == parcelaId);

        if (parcela == null)
            return null;

        return new HistorialParcelaResponse
        {
            ParcelaId = parcela.Id,
            ParcelaNombre = parcela.Nombre,
            Ubicacion = parcela.Ubicacion,
            SuperficieHa = parcela.SuperficieHa,
            Siembras = parcela.Siembras
                .OrderByDescending(s => s.FechaInicio)
                .Select(s => new HistorialSiembraItem
                {
                    SiembraId = s.Id,
                    CultivoNombre = s.Cultivo != null ? s.Cultivo.Nombre : "",
                    FechaInicio = s.FechaInicio,
                    FechaEstimadaCosecha = s.FechaEstimadaCosecha,
                    Estado = s.Estado != null ? s.Estado.Nombre : "",
                    MotivoCancelacion = s.MotivoCancelacion,
                    TotalRiegos = s.Riegos.Count,
                    FechaCosecha = s.Cosecha != null ? s.Cosecha.Fecha : null,
                    CantidadCosechada = s.Cosecha != null
                        ? s.Cosecha.ProductosCosecha.Sum(p => p.Cantidad)
                        : 0
                })
                .ToList()
        };
    }
}