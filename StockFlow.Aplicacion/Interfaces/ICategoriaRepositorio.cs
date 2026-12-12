using StockFlow.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Interfaces
{
    public interface ICategoriaRepositorio : IGenericRepository<Categoria>
    {
        Task<bool> ExisteCategoriaAsync(string nombre, CancellationToken ct);
        Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync(bool? Activo, CancellationToken ct);
        Task<bool> ExisteNombreCategoriaAsync(string nombre, Guid id, CancellationToken ct);

        Task<bool> ExisteCategoriaActivaAsync(Guid id, CancellationToken ct);
    }
}
