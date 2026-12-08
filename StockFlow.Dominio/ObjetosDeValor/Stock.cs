using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.ObjetosDeValor
{
    public sealed record Stock
    {
        public int StockAnterior { get; private set; }
        public int StockResultante { get; private set; }

        private Stock(int stockAnterior, int stockResultante)
        {
            StockAnterior = stockAnterior;
            StockResultante = stockResultante;
        }

        public static Result<Stock> Crear(int stockAnterior, int stockResultante)
        {
            if(stockAnterior < 0)
            {
                return Result<Stock>.Failure("El stock anterior no puede ser negativo.", Enums.ErrorType.Validation);
            }

            if(stockResultante < 0)
            {
                return Result<Stock>.Failure("El stock resultante no puede ser negativo.", Enums.ErrorType.Validation);
            }

            return Result<Stock>.Success(new Stock(stockAnterior, stockResultante));
        }
    }
}
