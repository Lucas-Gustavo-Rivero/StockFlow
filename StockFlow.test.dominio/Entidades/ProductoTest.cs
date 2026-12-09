using StockFlow.Dominio.Entidades;
using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.Entidades
{
    public class ProductoTest
    {
        #region Setup

        private readonly CodigoDeBarra _codigoValido;
        private readonly Dinero _precioValido;
        private readonly Inventario _inventarioValido;

        public ProductoTest()
        {
            _codigoValido = CodigoDeBarra.Crear("123123123").Value!;
            _precioValido = Dinero.Crear(1000).Value!;
            _inventarioValido = Inventario.Crear(100, 10).Value!;
        }

        #endregion

        #region Crear - Caso Válido

        [Theory]
        [InlineData("test",null,null)]
        [InlineData("test","testDescripcion",null)]
        [InlineData("test",null,"testMArca")]
        [InlineData("test","testDescripcion","testMarca")]
        [InlineData(" test  ", "  testDescripcion   ", "   testMarca  ")]
        public void Crear_EntradaValida_RetornaSuccess(string nombre, string? descripcion, string? marca)
        {
            //Arrenge
            Guid categoriaId = Guid.NewGuid();

            //ACT

            var resultado = Producto.Crear(nombre, descripcion, marca, _codigoValido, _precioValido, _inventarioValido, categoriaId);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(nombre.Trim(), resultado.Value.Nombre);
            Assert.Equal(descripcion?.Trim(), resultado.Value.Descripcion);
            Assert.Equal(marca?.Trim(), resultado.Value.Marca);
        }

        #endregion

        #region Crear - caso Inválido

        [Fact]
        public void Crear_NombreInvalido_RetornaFailure()
        {
            //Arrange
            Guid categoriaId = Guid.NewGuid();

            //Act

            var resultado = Producto.Crear(null!, null, null, _codigoValido, _precioValido, _inventarioValido, categoriaId);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatorio", resultado.Error);
        }

        [Fact]
        public void Crear_NombreVacio_RetornaFailure()
        {
            //Arrange
            Guid categoriaId = Guid.NewGuid();

            //Act

            var resultado = Producto.Crear("", null, null, _codigoValido, _precioValido, _inventarioValido, categoriaId);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatorio", resultado.Error);
        }

        [Fact]
        public void Crear_NombreConCaracteresMayorACientoCincuenta_RetornaFailure()
        {
            //Arrange
            Guid categoriaId = Guid.NewGuid();
            string nombre = new string('t', 151);

            //Act

            var resultado = Producto.Crear(nombre, null, null, _codigoValido, _precioValido, _inventarioValido, categoriaId);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("150 caracteres", resultado.Error);
        }

        [Fact]
        public void Crear_DescripcionConCaracteresMayorAQuinientos_RetornaFailure()
        {
            //Arrange
            Guid categoriaId = Guid.NewGuid();
            string nombre = "test";
            string descripcion = new string('t', 501);

            //Act

            var resultado = Producto.Crear(nombre, descripcion, null, _codigoValido, _precioValido, _inventarioValido, categoriaId);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("500 caracteres", resultado.Error);
        }

        [Fact]
        public void Crear_MarcaConCaracteresMayorACien_RetornaFailure()
        {
            //Arrange
            Guid categoriaId = Guid.NewGuid();
            string nombre = "test";
            string marca = new string('t', 101);

            //Act

            var resultado = Producto.Crear(nombre, null, marca, _codigoValido, _precioValido, _inventarioValido, categoriaId);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("100 caracteres", resultado.Error);
        }

        [Fact]
        public void Crear_CategoriaIdVacia_RetornaFailure()
        {
            //Act
            var resultado = Producto.Crear("test", null, null, _codigoValido, _precioValido, _inventarioValido, Guid.Empty);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatoria", resultado.Error);
        }

        #endregion


    }
}
