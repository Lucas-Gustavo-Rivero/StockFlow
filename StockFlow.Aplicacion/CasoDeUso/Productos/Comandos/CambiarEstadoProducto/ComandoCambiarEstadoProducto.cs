using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CambiarEstadoProducto
{
    public sealed record ComandoCambiarEstadoProducto(Guid id) : IRequest<Result>;
}
