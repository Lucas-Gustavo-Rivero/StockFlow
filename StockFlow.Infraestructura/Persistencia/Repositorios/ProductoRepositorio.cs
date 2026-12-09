using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Repositorios
{
    public class ProductoRepositorio: GenericRepository<Producto>, IProductoRepositorio
    {
        public ProductoRepositorio(AppDbContext context) : base(context) { }
    }
}
