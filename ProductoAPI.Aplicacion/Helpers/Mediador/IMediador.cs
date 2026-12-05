using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Helpers.Mediador
{
    public interface IMediador
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request);

        Task Send(IRequest request);
    }
}
