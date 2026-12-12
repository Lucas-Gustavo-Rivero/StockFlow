using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Helpers.Paginacion;
using StockFlow.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos
{
    public class CasoDeUsoObtenerProductos(IUnitOfWork uow) : IRequestHandler<ConsultaObtenerProductos, PaginacionResponse<ProductoResponseDto>>
    {
        public async Task<PaginacionResponse<ProductoResponseDto>> Handle(ConsultaObtenerProductos request, CancellationToken ct = default)
        {
            return await uow.Productos.ObtenerProductosAsync(request.Pagina, request.TamPagina, request.Buscar, request.CategoriaId, request.StockBajo, request.Activo, ct);
        }
    }
}
