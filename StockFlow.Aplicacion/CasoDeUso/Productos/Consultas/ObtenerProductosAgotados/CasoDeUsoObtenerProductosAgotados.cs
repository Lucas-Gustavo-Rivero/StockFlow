using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosAgotados
{
    public class CasoDeUsoObtenerProductosAgotados(IUnitOfWork uow) : IRequestHandler<ConsultaObtenerProductosAgotados, IReadOnlyList<ProductoResponseDto>>
    {
        public async Task<IReadOnlyList<ProductoResponseDto>> Handle(ConsultaObtenerProductosAgotados request, CancellationToken ct = default)
        {
            var productos = await uow.Productos.ObtenerProductosAgotadosAsync(ct);

            return productos.Select(p => p.ToDto()).ToList();
        }
    }
}
