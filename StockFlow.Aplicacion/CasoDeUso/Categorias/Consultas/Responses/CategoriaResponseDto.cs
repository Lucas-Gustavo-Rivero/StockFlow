using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses
{
    public sealed record CategoriaResponseDto(Guid Id, string Nombre, string? Descripcion, bool Activo);
}
