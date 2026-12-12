using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StockFlow.Api.Filtros
{
    public class FiltroValidacion : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            var fallos = new List<ValidationFailure>();

            foreach (var argumento in context.ActionArguments.Values)
            {
                fallos.AddRange(await ValidarArgumentos(argumento, context.HttpContext));
            }

            if (fallos.Count > 0)
            {
                var errores = fallos
                    .GroupBy(f => f.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray());

                context.Result = new BadRequestObjectResult(
                    new ValidationProblemDetails(errores) { Status = StatusCodes.Status400BadRequest });
                return;
            }

            await next();
        }

        private static async Task<List<ValidationFailure>> ValidarArgumentos(object? argumento, HttpContext httpContext)
        {
            if (argumento is null)
            {
                return [];
            }

            var tipoArgumento = typeof(IValidator<>).MakeGenericType(argumento.GetType());

            if (httpContext.RequestServices.GetService(tipoArgumento) is not IValidator validador)
            {
                return [];
            }

            var resultado = await validador.ValidateAsync(
                new ValidationContext<object>(argumento), httpContext.RequestAborted);

            return resultado.Errors;
        }
    }
}
