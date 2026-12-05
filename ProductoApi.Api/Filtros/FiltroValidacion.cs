using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProductoApi.Api.Filtros
{
    public sealed class FiltroValidacion : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach(var argumento in context.ActionArguments.Values)
            {
                await ValidarArgumentos(argumento, context.HttpContext);
            }
            
            await next();
        }

        private static async Task ValidarArgumentos(object? argumento, HttpContext httpContext)
        {
            if (argumento is null)
                return;

            var tipoArgumento = typeof(IValidator<>).MakeGenericType(argumento.GetType());

            if (httpContext.RequestServices.GetService(tipoArgumento) is not IValidator validador)
                return;

            var resultado = await validador.ValidateAsync(new ValidationContext<object>(argumento), httpContext.RequestAborted);

            if (!resultado.IsValid)
                throw new ValidationException(resultado.Errors);
        }
    }
}
