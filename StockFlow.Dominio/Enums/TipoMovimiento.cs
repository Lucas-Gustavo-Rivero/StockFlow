using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.Enums
{
    public enum TipoMovimiento
    {
        StockInicial = 1,
        Entrada = 2,
        Salida = 3,
        AjustePositivo = 4,
        AjusteNegativo = 5
    }
}
