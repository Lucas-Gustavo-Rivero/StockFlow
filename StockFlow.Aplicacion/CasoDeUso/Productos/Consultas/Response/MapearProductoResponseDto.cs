using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response
{
    internal static class MapearProductoResponseDto
    {
        internal static ProductoResponseDto ToDto(this Producto producto)
            => new ProductoResponseDto(producto.Id, producto.Nombre, producto.Descripcion, producto.Marca,
                producto.CodigoBarra.CodigoBarra, producto.Precio.Monto, producto.Inventario.StockActual, producto.Inventario.StockMinimo, producto.CategoriaId);
    }
}
