using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.Entidades
{
    public class Categoria
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string? Descripcion { get; private set; }
        public bool Activo { get; private set; }
        public DateTime FechaCreacion { get; private set; }

        private Categoria()
        {
        }

        private Categoria(string nombre, string? descripcion)
        {
            Id = Guid.CreateVersion7();
            Nombre = nombre;
            Descripcion = descripcion;
            Activo = true;
            FechaCreacion = DateTime.UtcNow;
        }

        public static Result<Categoria> Crear(string nombre, string? descripcion)
        {
            if(string.IsNullOrWhiteSpace(nombre))
            {
                return Result<Categoria>.Failure("El nombre de la categoria es obligatorio.", ErrorType.Validation);
            }

            if(nombre.Trim().Length > 100)
            {
                return Result<Categoria>.Failure("El nombre de la categoria solo puede tener 100 caracteres.", ErrorType.Validation);
            }

            if(descripcion is not null)
            {
                if(descripcion.Trim().Length > 250)
                {
                    return Result<Categoria>.Failure("La descripcion de la categoria solo puede tener 250 caracteres.", ErrorType.Validation);
                }
            }

            return Result<Categoria>.Success(new Categoria(nombre.Trim(), descripcion?.Trim()));
        }
    }
}
