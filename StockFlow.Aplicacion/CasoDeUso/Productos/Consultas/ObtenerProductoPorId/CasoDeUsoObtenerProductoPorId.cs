using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId
{
    public class CasoDeUsoObtenerProductoPorId(IUnitOfWork uow) : IRequestHandler<ConsultaObtenerProductoPorId, Result<ProductoResponseDto>>
    {
        public async Task<Result<ProductoResponseDto>> Handle(ConsultaObtenerProductoPorId request, CancellationToken ct = default)
        {
            var producto = await uow.Productos.GetByIdAsync(request.Id, ct);

            if(producto is null)
            {
                return Result<ProductoResponseDto>.Failure($"No existe el producto con el id {request.Id}", ErrorType.NotFound);
            }

            return Result<ProductoResponseDto>.Success(producto.ToDto());
        }
    }
}
