using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.ObjetosDeValor
{
    public class InventarioTest
    {

        #region Crear - Caso Válido


        [Theory]
        [InlineData(0,0)]
        [InlineData(0,12)]
        [InlineData(12,0)]
        [InlineData(12,12)]
        [InlineData(3,5)]
        public void Crear_StockActualYStockMinimoValidos_RetornaSuccess(int stockActual, int stockMinimo)
        {
            //Act
            var resultado = Inventario.Crear(stockActual, stockMinimo);

            //Assert

            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal((stockActual, stockMinimo), (resultado.Value.StockActual, resultado.Value.StockMinimo));
        }


        #endregion

        #region Crear - Caso Inválido

        [Theory]
        [InlineData(-1,-1)]
        [InlineData(1,-1)]
        [InlineData(-2,10)]

        public void Crear_StockActualYStockMinimoInvalidos_RetornaFailure(int stockActual, int stockMinimo)
        {
            //Act

            var resultado = Inventario.Crear(stockActual, stockMinimo);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("no puede ser negativo", resultado.Error);
        }

        #endregion

    }
}
