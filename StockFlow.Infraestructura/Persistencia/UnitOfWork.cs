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
        public IGenericRepository<Producto> Producto { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Producto = new GenericRepository<Producto>(context);
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
         => await _context.SaveChangesAsync(ct);
    }
}
