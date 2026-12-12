using FluentValidation;
using StockFlow.Api.DTOs.ProductoDTOs;

namespace StockFlow.Api.Validaciones.ProductoValidaciones
{
    internal sealed class CrearProductoDtoValidador: AbstractValidator<CrearProductoDto>
    {
        public CrearProductoDtoValidador()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("EL nombre del producto es obligatorio")
                .MaximumLength(150).WithMessage("El nombre del producto puede tener hasta 150 caracteres");

            RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripcion del producto puede tener hasta 500 caracteres.");

            RuleFor(x => x.Marca)
                .MaximumLength(100).WithMessage("La marca del producto puede tener hasta 100 caracteres.");

            RuleFor(x => x.CodigoBarra)
                .NotEmpty().WithMessage("El codigo de barras del producto es obligatorio.")
                .MaximumLength(50).WithMessage("El codigo de barras del producto puede tener hasta 50 caracteres");

            RuleFor(x => x.Precio)
                .GreaterThan(0).WithMessage("El precio del producto debe de ser positivvo.");

            RuleFor(x => x.StockInicial)
                .GreaterThanOrEqualTo(0).WithMessage("El stock inicial no puede ser negativo.");

            RuleFor(x => x.StockMinimo)
                .GreaterThanOrEqualTo(0).WithMessage("El stock minimmo no puede ser negativo.");

            RuleFor(x => x.CategoriaId)
                .NotEmpty().WithMessage("El id de la categoria es obligatoria.");
        }
    }
}
