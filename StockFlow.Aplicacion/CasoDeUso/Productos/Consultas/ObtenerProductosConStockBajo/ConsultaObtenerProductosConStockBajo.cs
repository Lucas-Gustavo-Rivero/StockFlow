using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosConStockBajo
{
    public sealed record ConsultaObtenerProductosConStockBajo() : IRequest<IReadOnlyList<ProductoResponseDto>>;
}
