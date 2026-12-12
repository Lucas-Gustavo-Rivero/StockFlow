using StockFlow.Dominio.Comun;
using StockFlow.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.Entidades
{
    public class Producto
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = string.Empty;
        public string? Descripcion { get; private set; }
        public string? Marca { get; private set; }
        public CodigoDeBarra CodigoBarra { get; private set; } = null!;
        public Dinero Precio { get; private set; } = null!;
        public Inventario Inventario { get; private set; } = null!;
        public Guid CategoriaId { get; private set; }
        public bool Activo { get; private set; }
        public DateTime FechaCreacion { get; private set; }
        public DateTime? FechaModificacion { get; private set; }

        private Producto()
        {
        }

        private Producto(string nombre, string? descripcion, string? marca, CodigoDeBarra codigoBarra, Dinero precio, Inventario inventario, Guid categoriaId)
        {
            Id = Guid.CreateVersion7();
            Nombre = nombre;
            Descripcion = descripcion;
            Marca = marca;
            CodigoBarra = codigoBarra;
            Precio = precio;
            Inventario = inventario;
            CategoriaId = categoriaId;
            Activo = true;
            FechaCreacion = DateTime.UtcNow;
            FechaModificacion = null;
        }

        public static Result<Producto> Crear(string nombre, string? descripcion, string? marca, CodigoDeBarra codigoDeBarra, 
            Dinero precio, Inventario inventario, Guid categoriaId)
        {
            var result = ValidarNombre(nombre);

            if(result.IsFailure)
            {
                return Result<Producto>.Failure(result.Error!, result.ErrorType);
            }

            result = ValidarDescripcion(descripcion);

            if(result.IsFailure)
            {
                return Result<Producto>.Failure(result.Error!, result.ErrorType);
            }

            result = ValidarMarca(marca);

            if (result.IsFailure)
            {
                return Result<Producto>.Failure(result.Error!, result.ErrorType);
            }

            if(categoriaId == Guid.Empty)
            {
                return Result<Producto>.Failure("La categoriaId es obligatoria.", Enums.ErrorType.Validation);
            }

            return Result<Producto>.Success(new Producto(nombre.Trim(), descripcion?.Trim(), marca?.Trim(), codigoDeBarra, precio, inventario, categoriaId));
        }

        public Result Actualizar(string nombre, string? descripcion, string? marca, CodigoDeBarra codigoBarra, Dinero precio, Inventario inventario, Guid categoriaId)
        {

            var result = ValidarNombre(nombre);

            if (result.IsFailure)
            {
                return Result<Producto>.Failure(result.Error!, result.ErrorType);
            }

            result = ValidarDescripcion(descripcion);

            if (result.IsFailure)
            {
                return Result<Producto>.Failure(result.Error!, result.ErrorType);
            }

            result = ValidarMarca(marca);

            if (result.IsFailure)
            {
                return Result<Producto>.Failure(result.Error!, result.ErrorType);
            }

            if (categoriaId == Guid.Empty)
            {
                return Result<Producto>.Failure("La categoriaId es obligatoria.", Enums.ErrorType.Validation);
            }

            Nombre = nombre.Trim();
            Descripcion = descripcion?.Trim();
            Marca = marca?.Trim();
            CodigoBarra = codigoBarra;
            Precio = precio;
            Inventario = inventario;
            CategoriaId = categoriaId;
            FechaModificacion = DateTime.UtcNow;

            return Result.Success();
        }
        public void CambiarEstado()
        {
            Activo = !Activo;
        }
        private static Result ValidarNombre(string nombre)
        {
            if(string.IsNullOrWhiteSpace(nombre))
            {
                return Result.Failure("El nombre del producto es obligatorio.", Enums.ErrorType.Validation);
            }

            if(nombre.Trim().Length > 150)
            {
                return Result.Failure("El nombre pude contener hasta 150 caracteres.", Enums.ErrorType.Validation);
            }

            return Result.Success();
        }

        private static Result ValidarDescripcion(string? descripcion)
        {
            if(descripcion is not null)
            {
                if(descripcion.Trim().Length > 500)
                {
                    return Result.Failure("La descripcion del producto puede contener hasta 500 caracteres.", Enums.ErrorType.Validation);
                }
            }

            return Result.Success();
        }

        private static Result ValidarMarca(string? marca)
        {
            if(marca is not null)
            {
                if(marca.Trim().Length > 100)
                {
                    return Result.Failure("La marca del producto puede contener hasta 100 caracteres.", Enums.ErrorType.Validation);
                }
            }

            return Result.Success();
        }
    }
}
