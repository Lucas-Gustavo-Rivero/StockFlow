using StockFlow.Dominio.Entidades;
using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.test.dominio.Entidades
{
    public class MovimientoStockTest
    {
        #region Setup

        private readonly Dinero _precioValido;
        private readonly CodigoDeBarra _codigoValido;
        private readonly Stock _stockValido;
        private readonly CantidadMovimiento _cantidadValida;

        public MovimientoStockTest()
        {
            _precioValido = Dinero.Crear(100).Value!;
            _codigoValido = CodigoDeBarra.Crear("123123123123").Value!;
            _stockValido = Stock.Crear(10, 15).Value!;
            _cantidadValida = CantidadMovimiento.Crear(5).Value!;
        }
        #endregion

        #region Crear - Entrada Valida

        [Fact]
        public void Crear_EntradaValida_RetornaSuccess()
        {
            //Arrange
            Guid productoId = Guid.NewGuid();
            TipoMovimiento tipo = TipoMovimiento.Entrada;
            MotivoMovimiento motivo = MotivoMovimiento.Reposicion;

            //Act

            var resultado = MovimientoStock.Crear(productoId, tipo, motivo, _cantidadValida, _stockValido);

            //Assert
            Assert.True(resultado.IsSuccess);
            Assert.NotNull(resultado.Value);
            Assert.Equal(productoId, resultado.Value.ProductoId);
            Assert.Equal(tipo, resultado.Value.Tipo);
            Assert.Equal(motivo, resultado.Value.Motivo);
        }
        [Fact]
        public void Crear_ConStockInicial_DebePermitirMotivoNull()
        {
            // Arrange
            var productoId = Guid.NewGuid();
            var tipo = TipoMovimiento.StockInicial;

            // Act
            var resultado = MovimientoStock.Crear(productoId, tipo, null, _cantidadValida, _stockValido);

            // Assert
            Assert.True(resultado.IsSuccess);
            Assert.Null(resultado.Value!.Motivo);
        }

        #endregion

        #region Crear - Entrada invalida


        [Fact]
        public void Crear_ProductoIdVacio_RetornaFailure()
        {
            //Arrange
            Guid productoId = Guid.Empty;
            TipoMovimiento tipo = TipoMovimiento.Entrada;
            MotivoMovimiento motivo = MotivoMovimiento.Reposicion;

            //Act

            var resultado = MovimientoStock.Crear(productoId, tipo, motivo, _cantidadValida, _stockValido);

            //Assert

            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("producto", resultado.Error);

        }

        [Theory]
        [InlineData(TipoMovimiento.Entrada)]
        [InlineData(TipoMovimiento.Salida)]
        [InlineData(TipoMovimiento.AjustePositivo)]
        [InlineData(TipoMovimiento.AjusteNegativo)]

        public void Crear_MovimientoSinMotivo_RetornaFailure(TipoMovimiento tipo)
        {
            //Arrange
            Guid productoId = Guid.NewGuid();

            //Act

            var resultado = MovimientoStock.Crear(productoId, tipo, null, _cantidadValida, _stockValido);

            //Assert
            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("motivo", resultado.Error);
        }


        [Fact]
        public void Crear_ConStockInicialYMotivo_DebeRetornarFailure()
        {
            // Arrange
            var productoId = Guid.NewGuid();
            var tipo = TipoMovimiento.StockInicial;
            var motivo = MotivoMovimiento.Reposicion;

            // Act
            var resultado = MovimientoStock.Crear(productoId, tipo, motivo, _cantidadValida, _stockValido);

            // Assert
            Assert.True(resultado.IsFailure);
            Assert.Equal(ErrorType.Validation, resultado.ErrorType);
            Assert.Contains("null", resultado.Error!, System.StringComparison.OrdinalIgnoreCase);
        }

        #endregion
    }
}
