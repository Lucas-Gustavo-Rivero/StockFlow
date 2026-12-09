using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Entidades;
using StockFlow.Infraestructura.Persistencia.Repositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IProductoRepositorio Productos { get; }

        public ICategoriaRepositorio Categorias { get; }

        public IMovimientoStockRepositorio MovimientosStock { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Productos = new ProductoRepositorio(context);
            Categorias = new CategoriaRepositorio(context);
            MovimientosStock = new MovimientoStockRepositorio(context);
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
         => await _context.SaveChangesAsync(ct);
    }
}
