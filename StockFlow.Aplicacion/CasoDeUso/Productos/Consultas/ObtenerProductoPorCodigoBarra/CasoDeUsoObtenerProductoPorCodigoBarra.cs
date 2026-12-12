using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorCodigoBarra
{
    public class CasoDeUsoObtenerProductoPorCodigoBarra(IUnitOfWork uok) : IRequestHandler<ConsultaObtenerProductoPorCodigoBarra, Result<ProductoResponseDto>>
    {
        public async Task<Result<ProductoResponseDto>> Handle(ConsultaObtenerProductoPorCodigoBarra request, CancellationToken ct = default)
        {
            var producto = await uok.Productos.ObtenerProductoPorCodigoBarraAsync(request.Codigo, ct);

            if(producto is null)
            {
                return Result<ProductoResponseDto>.Failure($"No existe el producto con el codigo de barras: {request.Codigo.Trim()}", ErrorType.NotFound);
            }

            return Result<ProductoResponseDto>.Success(producto.ToDto());
        }
    }
}
