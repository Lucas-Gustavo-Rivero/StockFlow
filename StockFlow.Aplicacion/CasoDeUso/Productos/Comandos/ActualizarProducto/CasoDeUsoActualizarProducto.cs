using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto
{
    public class CasoDeUsoActualizarProducto(IUnitOfWork uow) : IRequestHandler<ComandoActualizarProducto, Result>
    {
        public async Task<Result> Handle(ComandoActualizarProducto request, CancellationToken ct = default)
        {
            var producto = await uow.Productos.GetByIdAsync(request.id, ct);

            if(producto is null)
            {
                return Result.Failure($"No existe un producto con el id {request.id}", ErrorType.NotFound);
            }

            var resultadoInventario = Inventario.Crear(producto.Inventario.StockActual, request.StockMinimo);

            if(resultadoInventario.IsFailure)
            {
                return Result.Failure(resultadoInventario.Error!, resultadoInventario.ErrorType);
            }

            var resultadoPrecio = Dinero.Crear(request.Precio);

            if (resultadoPrecio.IsFailure)
            {
                return Result.Failure(resultadoPrecio.Error!, resultadoPrecio.ErrorType);
            }

            var resultadoCodigo = CodigoDeBarra.Crear(request.CodigoBarra);

            if (resultadoCodigo.IsFailure)
            {
                return Result.Failure(resultadoCodigo.Error!, resultadoCodigo.ErrorType);
            }

            var existeCodigo = await uow.Productos.ExisteCodigoDeBarraAsync(resultadoCodigo.Value!.CodigoBarra, request.id, ct);

            if(existeCodigo)
            {
                return Result.Failure($"Ya existe un producto con el codigo de barras: {resultadoCodigo.Value!.CodigoBarra}", ErrorType.Conflict);
            }

            var existeCategoria = await uow.Categorias.ExisteCategoriaActivaAsync(request.CategoriaId, ct);

            if(!existeCategoria)
            {
                return Result.Failure($"No existe la categoria con el id: {request.CategoriaId}", ErrorType.NotFound);
            }

            var resultadoProducto = producto.Actualizar(request.Nombre, request.Descripcion, request.Marca, resultadoCodigo.Value!, resultadoPrecio.Value!,
                resultadoInventario.Value!, request.CategoriaId);

            if(resultadoProducto.IsFailure)
            {
                return Result.Failure(resultadoProducto.Error!, resultadoProducto.ErrorType);
            }

            await uow.SaveChangesAsync(ct);

            return Result.Success();

        }
    }
}
