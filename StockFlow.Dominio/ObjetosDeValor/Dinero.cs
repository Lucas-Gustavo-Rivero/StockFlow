using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.ObjetosDeValor
{
    public sealed record Dinero
    {
        public decimal Monto { get; private set; }

        private Dinero(decimal monto)
        {
            Monto = monto;
        }

        public static Result<Dinero> Crear(decimal monto)
        {
            if(monto <= 0)
            {
                return Result<Dinero>.Failure("El monto debe de ser positivo.", ErrorType.Validation);
            }

            return Result<Dinero>.Success(new Dinero(monto));
        }
    }
}
