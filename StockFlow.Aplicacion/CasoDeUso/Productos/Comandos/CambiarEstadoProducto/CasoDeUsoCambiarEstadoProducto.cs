using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CambiarEstadoProducto
{
    public class CasoDeUsoCambiarEstadoProducto(IUnitOfWork uow) : IRequestHandler<ComandoCambiarEstadoProducto, Result>
    {
        public async Task<Result> Handle(ComandoCambiarEstadoProducto request, CancellationToken ct = default)
        {
            var producto = await uow.Productos.GetByIdAsync(request.id, ct);

            if(producto is null)
            {
                return Result.Failure($"No existe un producto con el id: {request.id}", ErrorType.NotFound);
            }

            producto.CambiarEstado();
            await uow.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
