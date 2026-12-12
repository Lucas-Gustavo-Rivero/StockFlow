using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses;
using StockFlow.Aplicacion.Helpers.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategorias
{
    public sealed record ConsultaObtenerCategorias(bool? Activo) : IRequest<IReadOnlyList<CategoriaResponseDto>>;
}
