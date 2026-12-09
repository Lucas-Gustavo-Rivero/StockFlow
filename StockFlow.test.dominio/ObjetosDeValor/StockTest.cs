using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.ObjetosDeValor
{
    public class StockTest
    {
        #region Crear - Caso Válido

        [Theory]
        [InlineData(0,0)]
        [InlineData(1,0)]
        [InlineData(0,1)]
        [InlineData(10,200)]
        public void Crear_StockAnteriorYStockResultadoValidos_RetornaSuccess(int stockAnterior, int stockResultante)
        {
            //Act
            var resultado = Stock.Crear(stockAnterior, stockResultante);

            //Assert
            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal((stockAnterior, stockResultante), (resultado.Value.StockAnterior, resultado.Value.StockResultante));
        }

        #endregion

        #region Crear - Caso Inválido

        [Theory]
        [InlineData(-2, -3)]
        [InlineData(-2, 10)]
        [InlineData(10, -2)]
        public void Crear_StockAnteriorYStockResultanteInvalidos_RetornaFailure(int stockAnterior, int stockResultante)
        {
            //Act
            var resultado = Stock.Crear(stockAnterior, stockResultante);

            //Assert
            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("no puede ser negativo", resultado.Error);
        }

        #endregion
    }
}
