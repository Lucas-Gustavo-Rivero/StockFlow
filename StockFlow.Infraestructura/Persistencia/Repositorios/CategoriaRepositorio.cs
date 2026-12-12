using Microsoft.EntityFrameworkCore;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Infraestructura.Persistencia.Repositorios
{
    public class CategoriaRepositorio : GenericRepository<Categoria>, ICategoriaRepositorio
    {
        public CategoriaRepositorio(AppDbContext context):base(context)
        {
        }

        public async Task<bool> ExisteCategoriaActivaAsync(Guid id, CancellationToken ct)
            => await _dbSet.AnyAsync(c => c.Id == id && c.Activo, ct);

        public async Task<bool> ExisteCategoriaAsync(string nombre, CancellationToken ct)
            => await _dbSet.AnyAsync(c => c.Nombre == nombre, ct);

        public async Task<bool> ExisteNombreCategoriaAsync(string nombre, Guid id, CancellationToken ct)
            => await _dbSet.AnyAsync(c => c.Nombre == nombre && c.Id != id, ct);

        public async Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync(bool? Activo, CancellationToken ct)
        {
            var query = _dbSet.AsQueryable();

            if(Activo is not null)
            {
                query = query.Where(c => c.Activo == Activo);
            }

            return await query.AsNoTracking().ToListAsync(ct);
        }
    }
}
