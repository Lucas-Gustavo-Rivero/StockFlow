using FluentValidation;
using StockFlow.Api.DTOs.ProductoDTOs;

namespace StockFlow.Api.Validaciones.ProductoValidaciones
{
    public class FiltrosProductoDtoValidador: AbstractValidator<FiltrosProductoDto>
    {
        private const int TamPagMax = 100;
        public FiltrosProductoDtoValidador()
        {
            RuleFor(x => x.Pagina)
                .GreaterThan(0).WithMessage("El numero de paginas tiene que ser positivo");

            RuleFor(x => x.TamPagina)
                .InclusiveBetween(1, TamPagMax).WithMessage($"El tamaño de la pagina debe ser entre 1 y {TamPagMax}");

            RuleFor(x => x.Buscar)
                .MaximumLength(200).WithMessage("El buscar puede tener hasta 200 caracteres");
        }
    }
}
