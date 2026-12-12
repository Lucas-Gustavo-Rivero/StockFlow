using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosConStockBajo
{
    public class CasoDeUsoObtenerProductosConStockBajo(IUnitOfWork uok) : IRequestHandler<ConsultaObtenerProductosConStockBajo, IReadOnlyList<ProductoResponseDto>>
    {
        public async Task<IReadOnlyList<ProductoResponseDto>> Handle(ConsultaObtenerProductosConStockBajo request, CancellationToken ct = default)
        {
            var productos = await uok.Productos.ObtenerProductosConStockBajoAsync(ct);

            return productos.Select(p => p.ToDto()).ToList();
        }
    }
}
