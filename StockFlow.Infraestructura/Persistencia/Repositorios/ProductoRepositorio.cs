using Microsoft.EntityFrameworkCore;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Paginacion;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Repositorios
{
    public class ProductoRepositorio: GenericRepository<Producto>, IProductoRepositorio
    {
        public ProductoRepositorio(AppDbContext context) : base(context) { }

        public async Task<bool> ExisteCodigoDeBarraAsync(string codigoBarra, CancellationToken ct)
            => await _dbSet.AnyAsync(p => p.CodigoBarra.CodigoBarra == codigoBarra, ct);

        public async Task<bool> ExisteCodigoDeBarraAsync(string codigoBarra, Guid productoId, CancellationToken ct)
            => await _dbSet.AnyAsync(p => p.CodigoBarra.CodigoBarra == codigoBarra && p.Id != productoId, ct);

        public async Task<bool> ExisteProductosActivoDeUnaCategoriAsync(Guid categoriaId, CancellationToken ct)
            => await _dbSet.AnyAsync(p => p.CategoriaId == categoriaId && p.Activo, ct);

        public async Task<Producto?> ObtenerProductoPorCodigoBarraAsync(string codigo, CancellationToken ct)
            => await _dbSet.FirstOrDefaultAsync(p => p.CodigoBarra.CodigoBarra == codigo.Trim(), ct);

        public async Task<IReadOnlyList<Producto>> ObtenerProductosAgotadosAsync(CancellationToken ct)
            => await _dbSet.AsNoTracking().Where(p => p.Activo && p.Inventario.StockActual == 0).ToListAsync(ct);

        public async Task<PaginacionResponse<ProductoResponseDto>> ObtenerProductosAsync(int pagina, int tamPagina, string? buscar, Guid? categoriaId, 
            bool stockBajo, bool? activo, CancellationToken ct)
        {
            var query = _dbSet.AsNoTracking();

            if(!string.IsNullOrWhiteSpace(buscar))
            {
                query = query.Where(p => p.Nombre.Contains(buscar.Trim()) || p.Marca != null && p.Marca.Contains(buscar.Trim()) || p.CodigoBarra.CodigoBarra.Contains(buscar.Trim()));
            }

            if(categoriaId != Guid.Empty && categoriaId != null)
            {
                query = query.Where(p => p.CategoriaId == categoriaId);
            }

            if(stockBajo)
            {
                query = query.Where(p => p.Activo && p.Inventario.StockActual <= p.Inventario.StockMinimo);
            }

            if(activo.HasValue)
            {
                query = query.Where(p => p.Activo == activo.Value);
            }

            var cantidadTotal = await query.CountAsync(ct);

            var items = await query.OrderBy(p => p.FechaCreacion).ThenBy(p => p.Id)
                .Skip((pagina - 1) * tamPagina)
                .Take(tamPagina)
                .Select(p => new ProductoResponseDto(
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Marca,
                    p.CodigoBarra.CodigoBarra,
                    p.Precio.Monto,
                    p.Inventario.StockActual,
                    p.Inventario.StockMinimo,
                    p.CategoriaId
                    )).ToListAsync(ct);

            return new PaginacionResponse<ProductoResponseDto>(items, pagina, tamPagina, cantidadTotal);
        }

        public async Task<IReadOnlyList<Producto>> ObtenerProductosConStockBajoAsync(CancellationToken ct)
            => await _dbSet.AsNoTracking().Where(p => p.Activo && p.Inventario.StockActual <= p.Inventario.StockMinimo).ToListAsync(ct);
    }
}
