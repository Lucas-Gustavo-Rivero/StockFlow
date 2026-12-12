using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace StockFlow.Api.Middlewares
{
    public class ManejadorGlobalExcepciones(ILogger<ManejadorGlobalExcepciones> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {

            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                logger.LogInformation("Solicitud cancelada por el cliente: {Metodo} {Ruta}",
                    httpContext.Request.Method, httpContext.Request.Path);
                httpContext.Response.StatusCode = 499;
                return true;
            }

            var (status, titulo, detalle) = exception switch
            {
                DbUpdateConcurrencyException =>
                    (StatusCodes.Status409Conflict,
                     "Conflicto de concurrencia",
                     "El recurso fue modificado por otra operación. Recarga los datos e intenta nuevamente."),
                _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor", "Ocurrio un error inesperado")
            };

            if(status >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Error no controlado en {Metodo} {Ruta}", httpContext.Request.Method, httpContext.Request.Path);
            }
            else
            {
                logger.LogWarning("{Titulo}: {Mensaje}", titulo, exception.Message);
            }


            ProblemDetails problema = new ProblemDetails { Status = status, Title = titulo, Detail = detalle };

            httpContext.Response.StatusCode = status; 

            await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken);

            return true;
        }
    }
}
