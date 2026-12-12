using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response
{
    public sealed record ProductoResponseDto(Guid Id, string Nombre, string? Descripcion, string? Marca, string CodigoBarra,
        decimal Precio, int StockActual, int StockMinimo, Guid CategoriaId);
}
