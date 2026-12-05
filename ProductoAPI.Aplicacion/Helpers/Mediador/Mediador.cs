using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductoAPI.Aplicacion.Helpers.Mediador
{
    public class Mediador(IServiceProvider sp) : IMediador
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var tipoHandle = typeof(IRequestHandle<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var casoDeUso = sp.GetRequiredService(tipoHandle);
            var metodo = tipoHandle.GetMethod("Handle")!;

            return await (Task<TResponse>)metodo.Invoke(casoDeUso, new object[] { request })!;
        }

        public async Task Send(IRequest request)
        {
            var tipoHandle = typeof(IRequestHandle<>).MakeGenericType(request.GetType());
            var casoDeUso = sp.GetRequiredService(tipoHandle);
            var metodo = tipoHandle.GetMethod("Handle")!;

            await (Task)metodo.Invoke(casoDeUso, new object[] { request })!;
        }
    }
}
