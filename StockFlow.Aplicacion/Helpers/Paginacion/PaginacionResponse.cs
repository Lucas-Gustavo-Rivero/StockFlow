using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace StockFlow.Aplicacion.Helpers.Paginacion
{
    public sealed record PaginacionResponse<T>(IReadOnlyList<T> Items, int Pagina, int TamPagina, int CantidadElem)
    {
        public int PaginasTotales => TamPagina == 0 ? 0 : (int)Math.Ceiling(CantidadElem / (double)TamPagina);
    }
}
