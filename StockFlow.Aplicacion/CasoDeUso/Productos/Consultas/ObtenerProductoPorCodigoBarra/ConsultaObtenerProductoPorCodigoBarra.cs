using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorCodigoBarra
{
    public sealed record ConsultaObtenerProductoPorCodigoBarra(string Codigo) : IRequest<Result<ProductoResponseDto>>;
}
