using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Helpers.Mediador
{
    public class Mediador(IServiceProvider sp) : IMediador
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        {
            var tipoHandle = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var casoDeUso = sp.GetRequiredService(tipoHandle);
            var metodo = tipoHandle.GetMethod("Handle")!;

            return await (Task<TResponse>)metodo.Invoke(casoDeUso, new object[] { request, ct })!;
        }
    }
}
