using AgroGestion.Application.DTOs.ProductosCosecha;
using AgroGestion.Application.Interfaces;
using AgroGestion.Domain.Entities;
using AgroGestion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroGestion.Infrastructure.Services;

public class ProductoCosechaService : IProductoCosechaService
{
    private readonly AppDbContext _context;

    public ProductoCosechaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductoCosechaResponse>> GetAllAsync()
    {
        var productos = await _context.ProductosCosecha
            .Include(p => p.Cosecha)
                .ThenInclude(c => c!.Siembra)
                    .ThenInclude(s => s!.Cultivo)
            .Include(p => p.UnidadMedida)
            .Include(p => p.DetallesVenta)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return productos.Select(MapToResponse).ToList();
    }

    public async Task<List<ProductoCosechaResponse>> GetByCosechaAsync(Guid cosechaId)
    {
        var productos = await _context.ProductosCosecha
            .Include(p => p.Cosecha)
                .ThenInclude(c => c!.Siembra)
                    .ThenInclude(s => s!.Cultivo)
            .Include(p => p.UnidadMedida)
            .Include(p => p.DetallesVenta)
            .Where(p => p.CosechaId == cosechaId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return productos.Select(MapToResponse).ToList();
    }

    public async Task<ProductoCosechaResponse?> GetByIdAsync(Guid id)
    {
        var producto = await _context.ProductosCosecha
            .Include(p => p.Cosecha)
                .ThenInclude(c => c!.Siembra)
                    .ThenInclude(s => s!.Cultivo)
            .Include(p => p.UnidadMedida)
            .Include(p => p.DetallesVenta)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto == null)
            return null;

        return MapToResponse(producto);
    }

    public async Task<ProductoCosechaResponse> CreateAsync(CreateProductoCosechaRequest request)
    {
        var cosechaExiste = await _context.Cosechas.AnyAsync(c => c.Id == request.CosechaId);
        if (!cosechaExiste)
            throw new Exception("La cosecha seleccionada no existe.");

        var unidadExiste = await _context.UnidadesMedida.AnyAsync(u => u.Id == request.UnidadMedidaId);
        if (!unidadExiste)
            throw new Exception("La unidad de medida seleccionada no existe.");

        if (request.Cantidad <= 0)
            throw new Exception("La cantidad cosechada debe ser mayor a cero.");

        var producto = new ProductoCosecha
        {
            Id = Guid.NewGuid(),
            CosechaId = request.CosechaId,
            UnidadMedidaId = request.UnidadMedidaId,
            Cantidad = request.Cantidad,
            Descripcion = request.Descripcion,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductosCosecha.Add(producto);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(producto.Id)
            ?? throw new Exception("Error al registrar el producto cosechado.");
    }

    public async Task<ProductoCosechaResponse?> UpdateAsync(Guid id, UpdateProductoCosechaRequest request)
    {
        var producto = await _context.ProductosCosecha
            .Include(p => p.UnidadMedida)
            .Include(p => p.DetallesVenta)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto == null)
            return null;

        var unidadExiste = await _context.UnidadesMedida.AnyAsync(u => u.Id == request.UnidadMedidaId);
        if (!unidadExiste)
            throw new Exception("La unidad de medida seleccionada no existe.");

        if (request.Cantidad <= 0)
            throw new Exception("La cantidad cosechada debe ser mayor a cero.");

        var unidadNueva = await _context.UnidadesMedida.FirstAsync(u => u.Id == request.UnidadMedidaId);

        var cantidadNuevaKg = ConvertirAKg(request.Cantidad, unidadNueva.Abreviatura);
        var cantidadVendidaKg = producto.DetallesVenta.Sum(d => d.Cantidad);

        if (cantidadNuevaKg < cantidadVendidaKg)
            throw new Exception("No se puede colocar una cantidad menor a la cantidad ya vendida.");

        producto.UnidadMedidaId = request.UnidadMedidaId;
        producto.Cantidad = request.Cantidad;
        producto.Descripcion = request.Descripcion;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(producto.Id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var producto = await _context.ProductosCosecha
            .Include(p => p.DetallesVenta)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto == null)
            return false;

        if (producto.DetallesVenta.Any())
            throw new Exception("No se puede eliminar el producto cosechado porque ya tiene ventas asociadas.");

        _context.ProductosCosecha.Remove(producto);
        await _context.SaveChangesAsync();

        return true;
    }

    private static ProductoCosechaResponse MapToResponse(ProductoCosecha producto)
    {
        var abreviaturaProducto = producto.UnidadMedida?.Abreviatura ?? "kg";
        var cantidadKg = ConvertirAKg(producto.Cantidad, abreviaturaProducto);
        var cantidadVendidaKg = producto.DetallesVenta.Sum(d => d.Cantidad);
        var stockDisponibleKg = cantidadKg - cantidadVendidaKg;
        var cantidadVendidaUnidadOriginal = ConvertirDesdeKg(cantidadVendidaKg, abreviaturaProducto);
        var stockDisponibleUnidadOriginal = ConvertirDesdeKg(stockDisponibleKg, abreviaturaProducto);

        return new ProductoCosechaResponse
        {
            Id = producto.Id,
            CosechaId = producto.CosechaId,
            SiembraId = producto.Cosecha?.SiembraId ?? Guid.Empty,
            CultivoNombre = producto.Cosecha?.Siembra?.Cultivo?.Nombre ?? "",
            UnidadMedidaId = producto.UnidadMedidaId,
            UnidadMedidaNombre = producto.UnidadMedida?.Nombre ?? "",
            UnidadMedidaAbreviatura = abreviaturaProducto,
            Cantidad = producto.Cantidad,
            CantidadVendida = decimal.Round(cantidadVendidaUnidadOriginal, 2),
            StockDisponible = decimal.Round(stockDisponibleUnidadOriginal, 2),
            CantidadKg = decimal.Round(cantidadKg, 2),
            CantidadVendidaKg = decimal.Round(cantidadVendidaKg, 2),
            StockDisponibleKg = decimal.Round(stockDisponibleKg, 2),
            Descripcion = producto.Descripcion,
            CreatedAt = producto.CreatedAt
        };
    }

    public static decimal ConvertirAKg(decimal cantidad, string abreviatura)
    {
        return abreviatura.ToLower() switch
        {
            "kg" => cantidad,
            "t" => cantidad * 1000m,
            "qq" => cantidad * 46m,
            _ => throw new Exception($"Unidad de medida no soportada: {abreviatura}")
        };
    }

    public static decimal ConvertirDesdeKg(decimal cantidadKg, string abreviatura)
    {
        return abreviatura.ToLower() switch
        {
            "kg" => cantidadKg,
            "t" => cantidadKg / 1000m,
            "qq" => cantidadKg / 46m,
            _ => throw new Exception($"Unidad de medida no soportada: {abreviatura}")
        };
    }
}