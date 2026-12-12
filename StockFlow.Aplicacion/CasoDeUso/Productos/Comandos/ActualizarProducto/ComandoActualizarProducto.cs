using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto
{
    public sealed record ComandoActualizarProducto(Guid id, string Nombre, string? Descripcion, string? Marca,
        string CodigoBarra, decimal Precio, int StockMinimo, Guid CategoriaId) : IRequest<Result>;
}
