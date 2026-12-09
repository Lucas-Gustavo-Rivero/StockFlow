using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Helpers.Mediador
{
    public interface IMediador
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default);
    }
}
