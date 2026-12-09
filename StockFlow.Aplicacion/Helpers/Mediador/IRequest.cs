using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Aplicacion.Helpers.Mediador
{
    public interface IRequest<TResponse> { }

    public interface IRequestHandler<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        Task<TResponse> Handle(TRequest request, CancellationToken ct = default);
    }
}
