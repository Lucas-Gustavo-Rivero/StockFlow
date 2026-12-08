using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.ObjetosDeValor
{
    public sealed record Inventario
    {
        public int StockActual { get; private set; }
        public int StockMinimo { get; private set; }

        private Inventario(int stockActual, int stockMinimo)
        {
            StockActual = stockActual;
            StockMinimo = stockMinimo;
        }

        public static Result<Inventario> Crear(int stockActual, int stockMinimo)
        {
            if(stockActual < 0)
            {
                return Result<Inventario>.Failure("El stock actual no puede ser negativo.", Enums.ErrorType.Validation);
            }

            if(stockMinimo < 0)
            {
                return Result<Inventario>.Failure("El stock minimo no puede ser negativo.", Enums.ErrorType.Validation);
            }

            return Result<Inventario>.Success(new Inventario(stockActual, stockMinimo));
        }
    }
}
