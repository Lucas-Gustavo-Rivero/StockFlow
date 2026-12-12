using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses
{
    internal static class MapearCategoriaResponseDto
    {
        internal static CategoriaResponseDto ToDto(this Categoria categoria) =>
            new CategoriaResponseDto(categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Activo);
    }
}
