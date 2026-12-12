using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Paginacion;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Interfaces
{
    public interface IProductoRepositorio : IGenericRepository<Producto>
    {
        Task<bool> ExisteCodigoDeBarraAsync(string codigoBarra, CancellationToken ct);
        Task<bool> ExisteCodigoDeBarraAsync(string codigoBarra, Guid productoId ,CancellationToken ct);
        Task<bool> ExisteProductosActivoDeUnaCategoriAsync(Guid categoriaId, CancellationToken ct);

        Task<PaginacionResponse<ProductoResponseDto>> ObtenerProductosAsync(int pagina, int tamPagina, string? buscar, Guid? categoriaId,
            bool stockBajo, bool? activo, CancellationToken ct);

        Task<Producto?> ObtenerProductoPorCodigoBarraAsync(string codigo, CancellationToken ct);

        Task<IReadOnlyList<Producto>> ObtenerProductosConStockBajoAsync(CancellationToken ct);

        Task<IReadOnlyList<Producto>> ObtenerProductosAgotadosAsync(CancellationToken ct);
    }

}
