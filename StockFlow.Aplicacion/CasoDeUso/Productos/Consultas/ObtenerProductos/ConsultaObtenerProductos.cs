using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Helpers.Paginacion;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos
{
    public sealed record ConsultaObtenerProductos(int Pagina, int TamPagina, string? Buscar, Guid? CategoriaId, bool StockBajo, bool? Activo)
        : IRequest<PaginacionResponse<ProductoResponseDto>>;
}
