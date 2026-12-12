using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto
{
    public sealed record ComandoCrearProducto(string Nombre, string? Descripcion, string? Marca,
        string CodigoBarra, decimal Precio, int StockInicial, int StockMinimo, Guid CategoriaId) : IRequest<Result<Guid>>;
}
