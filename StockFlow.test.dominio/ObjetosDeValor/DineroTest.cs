using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.ObjetosDeValor
{
    public class DineroTest
    {
        #region Crear - Casos válidos

        [Fact]
        public void Crear_MontoPositivo_RetornaSuccess()
        {
            //Arrange

            decimal monto = 100.50m;

            //Act

            var resultado = Dinero.Crear(monto);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(monto, resultado.Value.Monto);
        }

        [Theory]
        [InlineData(0.01)]
        [InlineData(1)]
        [InlineData(999999.99)]
        public void Crear_VariosMontos_RetornaSuccess(decimal monto)
        {
            //Act

            var resultado = Dinero.Crear(monto);

            //Assert
            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(monto, resultado.Value.Monto);
        }

        #endregion

        #region Crear - Caso Inválidos

        [Fact]
        public void Crear_MontoCero_RetornaFailure()
        {
            //Arrange

            decimal monto = 0;

            //Act

            var resultado = Dinero.Crear(monto);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("positivo", resultado.Error);
        }

        [Fact]
        public void Crear_MontoNegativo_RetornaFailure()
        {
            //Arrange

            decimal monto = -50.00m;

            //Act

            var resultado = Dinero.Crear(monto);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("positivo", resultado.Error);
            
        }

        #endregion
    }
}
