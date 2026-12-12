using Moq;
using StockFlow.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria;
using StockFlow.Aplicacion.Interfaces;
using StockFlow.Dominio.Entidades;
using StockFlow.Dominio.Enums;

namespace StockFlow.Test.Aplicacion.CasoDeUso.Categorias.Comandos.CrearCategoria
{
    public class CasoDeUsoCrearCategoriaTest
    {

        private readonly Mock<ICategoriaRepositorio> _categorias = new();
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly CasoDeUsoCrearCategoria _casoDeUso;

        public CasoDeUsoCrearCategoriaTest()
        {
            _uow.Setup(x => x.Categorias).Returns(_categorias.Object);
            _casoDeUso = new CasoDeUsoCrearCategoria(_uow.Object);
        }

        public static IEnumerable<Object[]> CategoriasInvalidas =>
        [
            ["", null!],
            [null!,null!],
            [new string('t', 101),null!],
            ["Test", new string('t', 251)]
        ];


        [Fact]
        public async Task Handle_CategoriaValida_LaGuardaYRetornaSuId()
        {
            //Arrange

            _categorias.Setup(x => x.ExisteCategoriaAsync(It.IsAny<String>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
            _categorias.Setup(x => x.AddAsync(It.IsAny<Categoria>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            //Act

            var resultado = await _casoDeUso.Handle(new ComandoCrearCategoria("Test", null));

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotEqual(Guid.Empty, resultado.Value);
            _categorias.Verify(x => x.AddAsync(It.Is<Categoria>(c => c.Id == resultado.Value && c.Nombre == "Test"),
                It.IsAny<CancellationToken>()), Times.Once);
            _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        }

        [Fact]
        public async Task Handle_NombreCategoriaExiste_NoLaGuardaYRetornaFailure()
        {
            //Arrange

            _categorias.Setup(x => x.ExisteCategoriaAsync("Test", It.IsAny<CancellationToken>())).ReturnsAsync(true);


            //Act

            var resultado = await _casoDeUso.Handle(new ComandoCrearCategoria("Test", null));

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Conflict, resultado.ErrorType);
            Assert.Contains("categoria con ese nombre", resultado.Error);
            _categorias.Verify(x => x.ExisteCategoriaAsync("Test", It.IsAny<CancellationToken>()), Times.Once);
            _categorias.Verify(x => x.AddAsync(It.IsAny<Categoria>(), It.IsAny<CancellationToken>()), Times.Never);
            _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory]
        [MemberData(nameof(CategoriasInvalidas))]
        public async Task Handle_CategoriaInvalida_NoLaGuardaNoVerificaExistenciaRetornaFailure(string nombre, string? descripcion)
        {
            //Act

            var resultado = await _casoDeUso.Handle(new ComandoCrearCategoria(nombre, descripcion));

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);

            _categorias.Verify(x => x.ExisteCategoriaAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            _categorias.Verify(x => x.AddAsync(It.IsAny<Categoria>(), It.IsAny<CancellationToken>()), Times.Never);
            _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }


        
    }
}















