using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.ObjetosDeValor
{
    public sealed record CodigoDeBarra
    {
        public string CodigoBarra { get; private set; }

        private CodigoDeBarra(string codigoBarra)
        {
            CodigoBarra = codigoBarra;
        }

        public static Result<CodigoDeBarra> Crear(string codigoBarra)
        {
            if(string.IsNullOrWhiteSpace(codigoBarra))
            {
                return Result<CodigoDeBarra>.Failure("El codigo de barras es obligatorio.", ErrorType.Validation);
            }

            if(codigoBarra.Trim().Length > 50)
            {
                return Result<CodigoDeBarra>.Failure("El codigo de barra puede tener hasta 50 caracteres.", ErrorType.Validation);
            }

            return Result<CodigoDeBarra>.Success(new CodigoDeBarra(codigoBarra.Trim()));
        }
    }
}
