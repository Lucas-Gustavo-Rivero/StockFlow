using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<Producto> Producto { get; } //Es un ejemplo, para el caso de producto y categoria vamos a tener que tener un irepositorioEntidad

        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
