using StockFlow.Dominio.Comun;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.ObjetosDeValor
{
    public sealed record CantidadMovimiento
    {
        public int Cantidad {  get; private set; }

        private CantidadMovimiento(int cantidad)
        {
            Cantidad = cantidad;
        }

        public static Result<CantidadMovimiento> Crear(int cantidad)
        {
            if(cantidad <= 0)
            {
                return Result<CantidadMovimiento>.Failure("La cantidad debe de ser positiva.", Enums.ErrorType.Validation);
            }

            return Result<CantidadMovimiento>.Success(new CantidadMovimiento(cantidad));
        }
    }
}
