using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CambiarEstadoCategoria
{
    public class CasoDeUsoCambiarEstadoCategoria(IUnitOfWork uow) : IRequestHandler<ComandoCambiarEstadoCategoria, Result>
    {
        public async Task<Result> Handle(ComandoCambiarEstadoCategoria request, CancellationToken ct = default)
        {
            var categoria = await uow.Categorias.GetByIdAsync(request.Id, ct);

            if(categoria is null)
            {
                return Result.Failure($"No existe una categoria con el id: {request.Id}", ErrorType.NotFound);
            }

            if(categoria.Activo is true)
            {
                var existeActivos = await uow.Productos.ExisteProductosActivoDeUnaCategoriAsync(request.Id, ct);

                if(existeActivos)
                {
                    return Result.Failure("No se puede desactivar la categoria si tiene productos activos.", ErrorType.Conflict);
                }
            }

            categoria.CambiarEstadoCategoria();

            await uow.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
