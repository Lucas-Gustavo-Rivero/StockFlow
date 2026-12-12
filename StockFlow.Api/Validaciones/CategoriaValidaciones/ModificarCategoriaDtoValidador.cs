using FluentValidation;
using StockFlow.Api.DTOs.CategoriaDTOs;

namespace StockFlow.Api.Validaciones.CategoriaValidaciones
{
    internal sealed class ModificarCategoriaDtoValidador: AbstractValidator<ModificarCategoriaDto>
    {
        public ModificarCategoriaDtoValidador()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre de la categoria es obligatoria.")
                .MaximumLength(100).WithMessage("El nombre de la categoria puede tener hasta 100 caracteres.");

            RuleFor(x => x.Descripcion)
                .MaximumLength(250).WithMessage("La descripcion de la categoria puede tener hasta 250 caracteres.");
        }
    }
}
