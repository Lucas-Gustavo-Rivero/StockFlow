using StockFlow.Dominio.Entidades;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.Entidades
{
    public class CategoriaTest
    {
        #region Crear - Caso Válido

        [Fact]
        public void Crear_NombreValidoYDescripcionNull_RetornaSuccess()
        {
            //Arrange

            string nombre = "Test-1";

            //Act

            var resultado = Categoria.Crear(nombre, null);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal((nombre, null), (resultado.Value.Nombre, resultado.Value.Descripcion));

        }

        [Fact]
        public void Crear_NombreValidoYDescripcionValida_RetornaSuccess()
        {
            //Arrange

            string nombre = "Test-2";
            string descripcion = "test-descripcion";

            //Act
            var resultado = Categoria.Crear(nombre, descripcion);

            //Assert
            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal((nombre, descripcion), (resultado.Value.Nombre, resultado.Value.Descripcion));
        }

        [Fact]
        public void Crear_NombreConEspaciosYDescripcionConEspacios_RetornaSuccess()
        {
            //Arrange

            string nombre = "   Test-2    ";
            string descripcion = "   test-descripcion    ";

            //Act
            var resultado = Categoria.Crear(nombre, descripcion);

            //Assert
            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal((nombre.Trim(), descripcion.Trim()), (resultado.Value.Nombre, resultado.Value.Descripcion));
        }


        #endregion

        #region Crear - Caso Inválido

        [Fact]
        public void Crear_NombreNull_RetornaFailure()
        {
            //Act

            var resultado = Categoria.Crear(null!, null);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatorio", resultado.Error);
        }

        [Fact]
        public void Crear_NombreVacio_RetornaFailure()
        {
            //Act
            var resultado = Categoria.Crear("", null);
            
            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatorio", resultado.Error);
        }

        [Fact]
        public void Crear_NombreCaracteresMayorACien_RetornaFailure()
        {
            //Arrange
            string nombre = new string('t', 101);

            //Act

            var resultado = Categoria.Crear(nombre, null);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("100 caracteres", resultado.Error);
        }

        [Fact]
        public void Crear_DescripcionCaracteresMayorADoscientosCincuenta()
        {
            //Arrange
            string nombre = "test";
            string descripcion = new string('t', 251);

            //Act

            var resultado = Categoria.Crear(nombre, descripcion);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("250 caracteres", resultado.Error);
        }

        #endregion

    }
}
