using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Helpers.Mediador
{

    public interface IRequest<TResponse>
    {
    }
    public interface IRequest
    {
    }

    public interface IRequestHandle<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        Task<TResponse> Handle(TRequest request);
    }    

    public interface IRequestHandle<TRequest> where TRequest : IRequest
    {
        Task Handle(TRequest request);
    }
}
