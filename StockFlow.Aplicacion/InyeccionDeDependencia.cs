using Microsoft.Extensions.DependencyInjection;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.ActualizarCategoria;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CambiarEstadoCategoria;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategoriaPorId;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.ObtenerCategorias;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Consultas.Responses;
using StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.ActualizarProducto;
using StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CambiarEstadoProducto;
using StockFlow.Aplicacion.CasoDeUso.Productos.Comandos.CrearProducto;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorCodigoBarra;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductoPorId;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductos;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosAgotados;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.ObtenerProductosConStockBajo;
using StockFlow.Aplicacion.CasoDeUso.Productos.Consultas.Response;
using StockFlow.Aplicacion.Helpers.Mediador;
using StockFlow.Aplicacion.Helpers.Paginacion;
using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion
{
    public static class InyeccionDeDependencia
    {
        public static IServiceCollection AgregarAplicacion(this IServiceCollection service)
        {
            service.AddTransient<IMediador, Mediador>();

            //CATEGORIA - CASO DE USO

            service.AddScoped<IRequestHandler<ComandoCrearCategoria, Result<Guid>>, CasoDeUsoCrearCategoria>();
            service.AddScoped<IRequestHandler<ConsultaObtenerCategoriaPorId, Result<CategoriaResponseDto>>, CasoDeUsoObtenerCategoriaPorId>();
            service.AddScoped<IRequestHandler<ConsultaObtenerCategorias, IReadOnlyList<CategoriaResponseDto>>, CasoDeUsoObtenerCategorias>();
            service.AddScoped<IRequestHandler<ComandoActualizarCategoria, Result>, CasoDeUsoActualizarCategoria>();
            service.AddScoped<IRequestHandler<ComandoCambiarEstadoCategoria, Result>, CasoDeUsoCambiarEstadoCategoria>();

            //PRODUCTO - CASO DE USO

            service.AddScoped<IRequestHandler<ComandoCrearProducto, Result<Guid>>, CasoDeUsoCrearProducto>();
            service.AddScoped <IRequestHandler<ConsultaObtenerProductoPorId, Result<ProductoResponseDto>>, CasoDeUsoObtenerProductoPorId>();
            service.AddScoped<IRequestHandler<ConsultaObtenerProductos, PaginacionResponse<ProductoResponseDto>>, CasoDeUsoObtenerProductos>();
            service.AddScoped<IRequestHandler<ConsultaObtenerProductoPorCodigoBarra, Result<ProductoResponseDto>>, CasoDeUsoObtenerProductoPorCodigoBarra>();
            service.AddScoped<IRequestHandler<ConsultaObtenerProductosConStockBajo, IReadOnlyList<ProductoResponseDto>>, CasoDeUsoObtenerProductosConStockBajo>();
            service.AddScoped<IRequestHandler<ConsultaObtenerProductosAgotados, IReadOnlyList<ProductoResponseDto>>, CasoDeUsoObtenerProductosAgotados>();
            service.AddScoped<IRequestHandler<ComandoActualizarProducto, Result>, CasoDeUsoActualizarProducto>();
            service.AddScoped<IRequestHandler<ComandoCambiarEstadoProducto, Result>, CasoDeUsoCambiarEstadoProducto>();


            return service;
        }
    }
}
