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
    }
}
