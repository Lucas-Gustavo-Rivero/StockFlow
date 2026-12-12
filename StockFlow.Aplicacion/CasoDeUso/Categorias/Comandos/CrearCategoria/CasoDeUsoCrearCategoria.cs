using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Entidades;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria
{
    public class CasoDeUsoCrearCategoria(IUnitOfWork uow) :
        IRequestHandler<ComandoCrearCategoria, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(ComandoCrearCategoria request, CancellationToken ct = default)
        {
            var resultado = Categoria.Crear(request.Nombre, request.Descripcion);

            if (resultado.IsFailure)
            {
                return Result<Guid>.Failure(resultado.Error!, resultado.ErrorType);
            }

            var categoria = resultado.Value!;

            var existeCategoria = await uow.Categorias.ExisteCategoriaAsync(categoria.Nombre, ct);

            if(existeCategoria)
            {
                return Result<Guid>.Failure("Ya existe una categoria con ese nombre", ErrorType.Conflict);
            }

            await uow.Categorias.AddAsync(categoria, ct);
            await uow.SaveChangesAsync(ct);

            return Result<Guid>.Success(categoria.Id);
        }
    }
}
