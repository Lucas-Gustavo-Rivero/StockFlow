using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Entidades;
using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto
{
    public class CasoDeUsoCrearProducto(IUnitOfWork uok) : IRequestHandler<ComandoCrearProducto, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(ComandoCrearProducto request, CancellationToken ct = default)
        {
            var resultadoCrear = CrearProducto(request.Nombre, request.Descripcion, request.Marca, request.CodigoBarra, request.Precio, 
                request.StockInicial, request.StockMinimo, request.CategoriaId);

            if(resultadoCrear.IsFailure)
            {
                return Result<Guid>.Failure(resultadoCrear.Error!, resultadoCrear.ErrorType);
            }

            var producto = resultadoCrear.Value!;

            var resultado = await ValidarProducto(producto, ct);
            
            if(resultado.IsFailure)
            {
                return Result<Guid>.Failure(resultado.Error!, resultado.ErrorType);
            }

            if (request.StockInicial > 0)
            {
                var Resultadomovimiento = CrearMovimiento(producto.Inventario.StockActual, producto.Id);

                if(Resultadomovimiento.IsFailure)
                {
                    return Result<Guid>.Failure(Resultadomovimiento.Error!, Resultadomovimiento.ErrorType);
                }

                var movimiento = Resultadomovimiento.Value!;

                await uok.MovimientosStock.AddAsync(movimiento, ct);
            }

            await uok.Productos.AddAsync(producto, ct);
            await uok.SaveChangesAsync(ct);

            return Result<Guid>.Success(producto.Id);
        }

        private Result<Producto> CrearProducto(string nombre, string? descripcion, string? marca, string codigoBarra, decimal precio, int stockInicial, int stockMinimo, Guid categoriaId)
        {
            var resultadoPrecio = Dinero.Crear(precio);

            if(resultadoPrecio.IsFailure)
            {
                return Result<Producto>.Failure(resultadoPrecio.Error!, resultadoPrecio.ErrorType);
            }

            var resultadoInventario = Inventario.Crear(stockInicial, stockMinimo);

            if(resultadoInventario.IsFailure)
            {
                return Result<Producto>.Failure(resultadoInventario.Error!, resultadoInventario.ErrorType);
            }

            var resultadoCodigoBarra = CodigoDeBarra.Crear(codigoBarra);

            if(resultadoCodigoBarra.IsFailure)
            {
                return Result<Producto>.Failure(resultadoCodigoBarra.Error!, resultadoCodigoBarra.ErrorType);
            }

            var resultadoProducto = Producto.Crear(nombre, descripcion, marca, resultadoCodigoBarra.Value!,
                    resultadoPrecio.Value!, resultadoInventario.Value!, categoriaId);

            if(resultadoProducto.IsFailure)
            {
                return Result<Producto>.Failure(resultadoProducto.Error!, resultadoProducto.ErrorType);
            }

            return Result<Producto>.Success(resultadoProducto.Value!);
        }

        private async Task<Result> ValidarProducto(Producto producto, CancellationToken ct)
        {
            var existeCodigoBarra = await uok.Productos.ExisteCodigoDeBarraAsync(producto.CodigoBarra.CodigoBarra, ct);

            if (existeCodigoBarra)
            {
                return Result.Failure($"Ya existe un producto con el codigo de barras: {producto.CodigoBarra.CodigoBarra}", ErrorType.Conflict);
            }

            var existeCategoria = await uok.Categorias.ExisteCategoriaActivaAsync(producto.CategoriaId, ct);

            if (!existeCategoria)
            {
                return Result.Failure($"No existe una categoria con el id {producto.CategoriaId}", ErrorType.NotFound);
            }

            return Result.Success();
        }

        private Result<MovimientoStock> CrearMovimiento(int stockInicial, Guid productoId)
        {
            var resultadoCantidadMov = CantidadMovimiento.Crear(stockInicial);

            if (resultadoCantidadMov.IsFailure)
            {
                return Result<MovimientoStock>.Failure(resultadoCantidadMov.Error!, resultadoCantidadMov.ErrorType);
            }

            var resultadoStock = Stock.Crear(0, stockInicial);

            if (resultadoStock.IsFailure)
            {
                return Result<MovimientoStock>.Failure(resultadoStock.Error!, resultadoStock.ErrorType);
            }

            var resultadoMovimiento = MovimientoStock.Crear(productoId, TipoMovimiento.StockInicial, null, resultadoCantidadMov.Value!, resultadoStock.Value!);

            if (resultadoMovimiento.IsFailure)
            {
                return Result<MovimientoStock>.Failure(resultadoMovimiento.Error!, resultadoMovimiento.ErrorType);
            }

            return Result<MovimientoStock>.Success(resultadoMovimiento.Value!);
        }
    }
}
