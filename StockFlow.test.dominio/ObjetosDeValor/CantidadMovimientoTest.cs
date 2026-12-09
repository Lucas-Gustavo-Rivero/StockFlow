using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.ObjetosDeValor
{
    public class CantidadMovimientoTest
    {
        #region Crear - Caso Válido

        [Fact]
        public void Crear_CantidadPositiva_RetornaSuccess()
        {
            //Arrange
            int cantidad = 10;

            //Act

            var resultado = CantidadMovimiento.Crear(cantidad);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(cantidad, resultado.Value.Cantidad);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(1000)]

        public void Crear_DistintasCantidaddes_RetornaSuccess(int cantidad)
        {
            //Act
            var resultado = CantidadMovimiento.Crear(cantidad);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(cantidad, resultado.Value.Cantidad);
        }

        #endregion

        #region Crear - Caso Inválido

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-1000)]
        public void Crear_CantidadInvalida_RetornaFailure(int cantidad)
        {
            //Act

            var resultado = CantidadMovimiento.Crear(cantidad);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("positiva", resultado.Error);
        }
        #endregion
    }
}
