using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria
{
    public class CasoDeUsoActualizarCategoria(IUnitOfWork uok) : IRequestHandler<ComandoActualizarCategoria, Result>
    {
        public async Task<Result> Handle(ComandoActualizarCategoria request, CancellationToken ct = default)
        {
            var categoria = await uok.Categorias.GetByIdAsync(request.Id, ct);

            if(categoria is null)
            {
                return Result.Failure($"No existe una categoria con el id: {request.Id}", ErrorType.NotFound);
            }

            var existeNombre = await uok.Categorias.ExisteNombreCategoriaAsync(request.Nombre.Trim(), request.Id, ct);

            if(existeNombre)
            {
                return Result.Failure($"Ya existe el nombre - {request.Nombre.Trim()} - para alguna categoria", ErrorType.Conflict);
            }

            var resultado = categoria.ActualiarCategoria(request.Nombre, request.Descripcion);

            if(resultado.IsFailure)
            {
                return Result.Failure(resultado.Error!, resultado.ErrorType);
            }

            await uok.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
