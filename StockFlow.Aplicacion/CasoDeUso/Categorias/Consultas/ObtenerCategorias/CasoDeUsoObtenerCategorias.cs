using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategorias
{
    public class CasoDeUsoObtenerCategorias(IUnitOfWork uok) : IRequestHandler<ConsultaObtenerCategorias, IReadOnlyList<CategoriaResponseDto>>
    {
        public async Task<IReadOnlyList<CategoriaResponseDto>> Handle(ConsultaObtenerCategorias request, CancellationToken ct = default)
        {
            var categorias = await uok.Categorias.ObtenerCategoriasAsync(request.Activo, ct);

            return categorias.Select(c => c.ToDto()).ToList();
        }
    }
}
