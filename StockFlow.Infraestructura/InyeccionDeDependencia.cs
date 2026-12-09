using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Infraestructura.Persistencia;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura
{
    public static class InyeccionDeDependencia
    {
        public static IServiceCollection AgregarInfraestructura(this IServiceCollection service, IConfiguration config)
        {
            service.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            });

            service.AddScoped<IUnitOfWork, UnitOfWork>();
            return service;
        }
    }
}
