using Microsoft.AspNetCore.Mvc;
using StockFlow.Dominio.Comun;
using StockFlow.Dominio.Enums;

namespace StockFlow.Api.Extensiones
{
    public static class ResultExtensions
    {
        public static ObjectResult ToProblemResult(this Result result)
        {
            var (status, titulo) = result.ErrorType switch
            {
                ErrorType.Validation => (StatusCodes.Status400BadRequest, "Solicitud invalida"),
                ErrorType.NotFound => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
                ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflicto"),
                _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
            };

            var detalle = status == StatusCodes.Status500InternalServerError ? "Ocurrio un error inesperado" : result.Error;

            return new ObjectResult(new ProblemDetails { Status = status, Title = titulo, Detail = detalle })
            {
                StatusCode = status
            };
        }
    }
}
