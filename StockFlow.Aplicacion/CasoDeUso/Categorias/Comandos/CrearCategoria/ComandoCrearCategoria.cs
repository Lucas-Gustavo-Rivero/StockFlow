using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria
{
    public sealed record ComandoCrearCategoria(string Nombre, string? Descripcion) : IRequest<Result<Guid>>;
}
