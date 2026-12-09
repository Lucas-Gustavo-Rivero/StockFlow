using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Entidades;
using StockFlow.Infraestructura.Persistencia.Configuraciones;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Repositorios
{
    public class MovimientoStockRepositorio : GenericRepository<MovimientoStock>, IMovimientoStockRepositorio
    {
        public MovimientoStockRepositorio(AppDbContext context): base(context)
        {
        }
    }
}
