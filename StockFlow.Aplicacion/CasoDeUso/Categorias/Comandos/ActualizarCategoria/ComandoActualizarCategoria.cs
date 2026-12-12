using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria
{
    public sealed record ComandoActualizarCategoria(Guid Id, string Nombre, string? Descripcion) : IRequest<Result>;
}
