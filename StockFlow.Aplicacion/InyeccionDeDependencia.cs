using Microsoft.Extensions.DependencyInjection;
using StockFlow.Aplicacion.Helpers.Mediador;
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


            return service;
        }
    }
}
