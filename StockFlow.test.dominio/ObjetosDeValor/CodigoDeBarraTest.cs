using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.ObjetosDeValor
{
    public class CodigoDeBarraTest
    {
        #region Crear - Caso Válido

        [Fact]
        public void Crear_CodigoDeBarraValido_RetornaSuccess()
        {
            //Arrange

            string codigo = "123123123123";

            //Act

            var resultado = CodigoDeBarra.Crear(codigo);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(codigo, resultado.Value.CodigoBarra);
        }

        [Fact]
        public void Crear_CodigoDeBarraConEspacios_RetornaSuccess()
        {
            //Arrange

            string codigo = "     123123123123123           ";

            //Act

            var resultado = CodigoDeBarra.Crear(codigo);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(codigo.Trim(), resultado.Value.CodigoBarra);
        }

        #endregion

        #region Crear - Caso Inválido

        [Fact]
        public void Crear_CodigoDeBarraNull_RetornaFailure()
        {
            //Act

            var resultado = CodigoDeBarra.Crear(null!);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatorio", resultado.Error);
        }

        [Fact]
        public void Crear_CodigoDeBarraVacio_RetornaFailure()
        {
            //Act

            var resultado = CodigoDeBarra.Crear("");

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("obligatorio", resultado.Error);
        }

        [Fact]
        public void Crear_CodigoDeBarraMasDe50Caracteres_RetornaFailure()
        {
            //Arrange 
            string codigo = new string('1', 51);

            //Act

            var result = CodigoDeBarra.Crear(codigo);

            //Assert

            Assert.True(result.IsFailure);
            Assert.Equal(ErrorType.Validation, result.ErrorType);
            Assert.Contains("50 caracteres", result.Error);
        }
        #endregion
    }
}
