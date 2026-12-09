using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.Enums
{
    public enum MotivoMovimiento
    {
        Venta = 1,
        Perdida = 2,
        Deterioro = 3,
        Vencimiento = 4,
        CorreccionInventario = 5,
        Reposicion = 6,
        Otro = 7,
        Devolucion = 8
    }
}
