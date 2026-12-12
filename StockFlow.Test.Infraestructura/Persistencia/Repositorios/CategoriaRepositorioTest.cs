using StockFlow.Dominio.Entidades;
using StockFlow.Infraestructura.Persistencia.Repositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Test.Infraestructura.Persistencia.Repositorios
{
    public class CategoriaRepositorioTest
    {
        [Fact]
        public async Task ExisteCategoriaAsync_CategoriaGuardada_RetornaTrue()
        {
            var nombre = $"CategoriaTest-{Guid.NewGuid():N}";
            var resultadoCreacion = Categoria.Crear(nombre, null);

            Assert.True(resultadoCreacion.IsSuccess);

            var categoria = resultadoCreacion.Value!;

            await using var context = TestDbContextFactory.Create();

            var repositorio = new CategoriaRepositorio(context);

            try
            {
                await repositorio.AddAsync(categoria);
                await context.SaveChangesAsync();

                Assert.True(await repositorio.ExisteCategoriaAsync(nombre, CancellationToken.None));
            }
            finally
            {
                context.Categorias.Remove(categoria);
                await context.SaveChangesAsync();
            }
        }

        [Fact]
        public async Task ExisteCategoriaAsync_CategoriaNoGuardada_RetornaFalse()
        {
            await using var context = TestDbContextFactory.Create();

            var repositorio = new CategoriaRepositorio(context);

            string nombreInexistente = $"Inexistente-{Guid.NewGuid()}";

            Assert.False(await repositorio.ExisteCategoriaAsync(nombreInexistente, CancellationToken.None));
            
        }
    }
}
