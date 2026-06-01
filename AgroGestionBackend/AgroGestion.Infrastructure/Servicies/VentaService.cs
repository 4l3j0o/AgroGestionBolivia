using AgroGestion.Application.DTOs.Ventas;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class VentaService : IVentaService
{
    private readonly AppDbContext _context;

    public VentaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VentaResponse>> GetAllAsync()
    {
        return await _context.Ventas
            .Include(v => v.Usuario)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.ProductoCosecha)
                    .ThenInclude(p => p!.UnidadMedida)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.ProductoCosecha)
                    .ThenInclude(p => p!.Cosecha)
                        .ThenInclude(c => c!.Siembra)
                            .ThenInclude(s => s!.Cultivo)
            .OrderByDescending(v => v.Fecha)
            .Select(v => new VentaResponse
            {
                Id = v.Id,
                UsuarioId = v.UsuarioId,
                UsuarioNombre = v.Usuario != null ? v.Usuario.Nombre : "",
                Comprador = v.Comprador,
                Fecha = v.Fecha,
                TotalVenta = v.TotalVenta,
                CreatedAt = v.CreatedAt,
                Detalles = v.DetallesVenta.Select(d => new DetalleVentaResponse
                {
                    Id = d.Id,
                    ProductoCosechaId = d.ProductoCosechaId,
                    ProductoDescripcion = d.ProductoCosecha != null ? d.ProductoCosecha.Descripcion ?? "" : "",
                    CultivoNombre = d.ProductoCosecha != null &&
                                    d.ProductoCosecha.Cosecha != null &&
                                    d.ProductoCosecha.Cosecha.Siembra != null &&
                                    d.ProductoCosecha.Cosecha.Siembra.Cultivo != null
                        ? d.ProductoCosecha.Cosecha.Siembra.Cultivo.Nombre
                        : "",
                    UnidadMedidaId = d.ProductoCosecha != null ? d.ProductoCosecha.UnidadMedidaId : 0,
                    UnidadMedidaNombre = d.ProductoCosecha != null && d.ProductoCosecha.UnidadMedida != null
                    ? d.ProductoCosecha.UnidadMedida.Nombre
                    : "",
                    UnidadMedidaAbreviatura = d.ProductoCosecha != null && d.ProductoCosecha.UnidadMedida != null
                     ? d.ProductoCosecha.UnidadMedida.Abreviatura
                    : "",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<VentaResponse?> GetByIdAsync(Guid id)
    {
        var venta = await _context.Ventas
            .Include(v => v.Usuario)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.ProductoCosecha)
                    .ThenInclude(p => p!.UnidadMedida)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.ProductoCosecha)
                    .ThenInclude(p => p!.Cosecha)
                        .ThenInclude(c => c!.Siembra)
                            .ThenInclude(s => s!.Cultivo)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null)
            return null;

        return MapToResponse(venta);
    }

    public async Task<VentaResponse> CreateAsync(CreateVentaRequest request, Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(request.Comprador))
            throw new Exception("El comprador es obligatorio.");

        if (request.Detalles == null || !request.Detalles.Any())
            throw new Exception("La venta debe tener al menos un producto.");

        var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);
        if (!usuarioExiste)
            throw new Exception("El usuario responsable no existe.");

        foreach (var detalle in request.Detalles)
        {
            if (detalle.Cantidad <= 0)
                throw new Exception("La cantidad vendida debe ser mayor a cero.");

            if (detalle.PrecioUnitario <= 0)
                throw new Exception("El precio unitario debe ser mayor a cero.");

            var unidadVenta = await _context.UnidadesMedida.FirstOrDefaultAsync(u => u.Id == detalle.UnidadMedidaId);
            if (unidadVenta == null)
                throw new Exception("La unidad de medida de venta no existe.");

            var producto = await _context.ProductosCosecha
                .Include(p => p.UnidadMedida)
                .Include(p => p.DetallesVenta)
                .FirstOrDefaultAsync(p => p.Id == detalle.ProductoCosechaId);

            if (producto == null)
                throw new Exception("Uno de los productos cosechados no existe.");

            var stockTotalKg = ProductoCosechaService.ConvertirAKg(
                producto.Cantidad,
                producto.UnidadMedida?.Abreviatura ?? "kg"
            );

            var vendidoKg = producto.DetallesVenta.Sum(d => d.Cantidad);
            var stockDisponibleKg = stockTotalKg - vendidoKg;
            var cantidadSolicitadaKg = ProductoCosechaService.ConvertirAKg(detalle.Cantidad, unidadVenta.Abreviatura);

            if (cantidadSolicitadaKg > stockDisponibleKg)
            {
                var stockVisible = ProductoCosechaService.ConvertirDesdeKg(
                    stockDisponibleKg,
                    unidadVenta.Abreviatura
                );

                throw new Exception($"No hay stock suficiente. Stock disponible: {decimal.Round(stockVisible, 2)} {unidadVenta.Abreviatura}.");
            }
        }

        var venta = new Venta
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Comprador = request.Comprador.Trim(),
            Fecha = request.Fecha,
            CreatedAt = DateTime.UtcNow,
            TotalVenta = 0
        };

        foreach (var detalleRequest in request.Detalles)
        {
            var unidadVenta = await _context.UnidadesMedida.FirstAsync(u => u.Id == detalleRequest.UnidadMedidaId);
            var cantidadKg = ProductoCosechaService.ConvertirAKg(detalleRequest.Cantidad, unidadVenta.Abreviatura);
            var subtotal = detalleRequest.Cantidad * detalleRequest.PrecioUnitario;

            venta.DetallesVenta.Add(new DetalleVenta
            {
                Id = Guid.NewGuid(),
                ProductoCosechaId = detalleRequest.ProductoCosechaId,
                Cantidad = cantidadKg,
                PrecioUnitario = detalleRequest.PrecioUnitario,
                Subtotal = subtotal,
                CreatedAt = DateTime.UtcNow
            });

            venta.TotalVenta += subtotal;
        }

        _context.Ventas.Add(venta);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(venta.Id)
            ?? throw new Exception("Error al registrar la venta.");
    }

    public async Task<VentaResponse?> UpdateAsync(Guid id, UpdateVentaRequest request)
    {
        var venta = await _context.Ventas
            .Include(v => v.DetallesVenta)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null)
            return null;

        if (string.IsNullOrWhiteSpace(request.Comprador))
            throw new Exception("El comprador es obligatorio.");

        if (request.Detalles == null || !request.Detalles.Any())
            throw new Exception("La venta debe tener al menos un producto.");

        foreach (var detalle in request.Detalles)
        {
            if (detalle.Cantidad <= 0)
                throw new Exception("La cantidad vendida debe ser mayor a cero.");

            if (detalle.PrecioUnitario <= 0)
                throw new Exception("El precio unitario debe ser mayor a cero.");

            var unidadVenta = await _context.UnidadesMedida.FirstOrDefaultAsync(u => u.Id == detalle.UnidadMedidaId);
            if (unidadVenta == null)
                throw new Exception("La unidad de medida de venta no existe.");

            var producto = await _context.ProductosCosecha
                .Include(p => p.UnidadMedida)
                .Include(p => p.DetallesVenta)
                .FirstOrDefaultAsync(p => p.Id == detalle.ProductoCosechaId);

            if (producto == null)
                throw new Exception("Uno de los productos cosechados no existe.");

            var vendidoPorOtrasVentasKg = producto.DetallesVenta
                .Where(d => d.VentaId != id)
                .Sum(d => d.Cantidad);

            var stockTotalKg = ProductoCosechaService.ConvertirAKg(
                producto.Cantidad,
                producto.UnidadMedida?.Abreviatura ?? "kg"
            );

            var stockDisponibleKg = stockTotalKg - vendidoPorOtrasVentasKg;
            var cantidadSolicitadaKg = ProductoCosechaService.ConvertirAKg(detalle.Cantidad, unidadVenta.Abreviatura);

            if (cantidadSolicitadaKg > stockDisponibleKg)
            {
                var stockVisible = ProductoCosechaService.ConvertirDesdeKg(
                    stockDisponibleKg,
                    unidadVenta.Abreviatura
                );

                throw new Exception($"No hay stock suficiente. Stock disponible: {decimal.Round(stockVisible, 2)} {unidadVenta.Abreviatura}.");
            }
        }

        _context.DetallesVenta.RemoveRange(venta.DetallesVenta);

        venta.Comprador = request.Comprador.Trim();
        venta.Fecha = request.Fecha;
        venta.TotalVenta = 0;

        foreach (var detalleRequest in request.Detalles)
        {
            var unidadVenta = await _context.UnidadesMedida.FirstAsync(u => u.Id == detalleRequest.UnidadMedidaId);
            var cantidadKg = ProductoCosechaService.ConvertirAKg(detalleRequest.Cantidad, unidadVenta.Abreviatura);
            var subtotal = detalleRequest.Cantidad * detalleRequest.PrecioUnitario;

            venta.DetallesVenta.Add(new DetalleVenta
            {
                Id = Guid.NewGuid(),
                VentaId = venta.Id,
                ProductoCosechaId = detalleRequest.ProductoCosechaId,
                Cantidad = cantidadKg,
                PrecioUnitario = detalleRequest.PrecioUnitario,
                Subtotal = subtotal,
                CreatedAt = DateTime.UtcNow
            });

            venta.TotalVenta += subtotal;
        }

        await _context.SaveChangesAsync();

        return await GetByIdAsync(venta.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var venta = await _context.Ventas
            .Include(v => v.DetallesVenta)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null)
            return false;

        _context.DetallesVenta.RemoveRange(venta.DetallesVenta);
        _context.Ventas.Remove(venta);

        await _context.SaveChangesAsync();

        return true;
    }

    private static VentaResponse MapToResponse(Venta venta)
    {
        return new VentaResponse
        {
            Id = venta.Id,
            UsuarioId = venta.UsuarioId,
            UsuarioNombre = venta.Usuario?.Nombre ?? "",
            Comprador = venta.Comprador,
            Fecha = venta.Fecha,
            TotalVenta = venta.TotalVenta,
            CreatedAt = venta.CreatedAt,
            Detalles = venta.DetallesVenta.Select(d =>
            {
                var abreviaturaProducto = d.ProductoCosecha?.UnidadMedida?.Abreviatura ?? "kg";
                var cantidadVisible = ProductoCosechaService.ConvertirDesdeKg(d.Cantidad, abreviaturaProducto);

                return new DetalleVentaResponse
                {
                    Id = d.Id,
                    ProductoCosechaId = d.ProductoCosechaId,
                    ProductoDescripcion = d.ProductoCosecha?.Descripcion ?? "",
                    CultivoNombre = d.ProductoCosecha?.Cosecha?.Siembra?.Cultivo?.Nombre ?? "",
                    UnidadMedidaId = d.ProductoCosecha?.UnidadMedidaId ?? 0,
                    UnidadMedidaNombre = d.ProductoCosecha?.UnidadMedida?.Nombre ?? "",
                    UnidadMedidaAbreviatura = abreviaturaProducto,
                    Cantidad = decimal.Round(cantidadVisible, 2),
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                };
            }).ToList()
        };
    }
}