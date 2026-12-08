using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.Entidades
{
    public class MovimientoStock
    {
        public Guid Id { get; private set; }
        public Guid ProductoId { get; private set; }
        public TipoMovimiento Tipo { get; private set; }
        public MotivoMovimiento? Motivo { get; private set; }
        public CantidadMovimiento Cantidad { get; private set; } = null!;
        public Stock Stock { get; private set; } = null!;
        public DateTime Fecha {  get; private set; }


        private MovimientoStock() { }

        private MovimientoStock(Guid productoId, TipoMovimiento tipo, MotivoMovimiento? motivo, CantidadMovimiento cantidad, Stock stock)
        {
            Id = Guid.CreateVersion7();
            ProductoId = productoId;
            Tipo = tipo;
            Motivo = motivo;
            Cantidad = cantidad;
            Stock = stock;
            Fecha = DateTime.UtcNow;
        }

        public static Result<MovimientoStock> Crear(Guid productoId, TipoMovimiento tipo, MotivoMovimiento? motivo, CantidadMovimiento cantidad, Stock stock)
        {
            if (productoId == Guid.Empty)
            {
                return Result<MovimientoStock>.Failure(
                    "El ID del producto es requerido.",
                    ErrorType.Validation);
            }

            if (tipo != TipoMovimiento.StockInicial && motivo == null)
            {
                return Result<MovimientoStock>.Failure(
                    "El motivo es obligatorio para este tipo de movimiento.",
                    ErrorType.Validation);
            }

            if (tipo == TipoMovimiento.StockInicial && motivo != null)
            {
                return Result<MovimientoStock>.Failure(
                    "El motivo debe ser null para movimientos de StockInicial.",
                    ErrorType.Validation);
            }

            return Result<MovimientoStock>.Success(
                new MovimientoStock(productoId, tipo, motivo, cantidad, stock)
            );
        }
    }
}
