using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId
{
    public sealed record ConsultaObtenerCategoriaPorId(Guid Id) : IRequest<Result<CategoriaResponseDto>>;
}
