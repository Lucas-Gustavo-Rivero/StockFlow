using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Interfaces
{
    public interface IUnitOfWork
    {
        IProductoRepositorio Productos { get; }
        ICategoriaRepositorio Categorias { get; }
        IMovimientoStockRepositorio MovimientosStock { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
