using Microsoft.EntityFrameworkCore;
using StockFlow.Infraestructura.Persistencia;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Test.Infraestructura
{
    internal class TestDbContextFactory
    {
        public static AppDbContext Create()
        {
            var connectionString = Environment.GetEnvironmentVariable("STOCKFLOW_TEST_CONNECTION")
                ?? throw new InvalidOperationException("Falta configurar la variable STOCKFLOW_TEST_CONNECTION.");

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new AppDbContext(options);
        }
    }
}
