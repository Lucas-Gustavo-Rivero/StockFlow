using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CambiarEstadoCategoria
{
    public sealed record ComandoCambiarEstadoCategoria(Guid Id) : IRequest<Result>;
}
