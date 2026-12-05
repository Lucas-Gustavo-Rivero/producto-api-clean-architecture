using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductoApi.Dominio.Excepciones;
using ProductoAPI.Aplicacion.Excepciones;
using FluentValidation;

namespace ProductoApi.Api.Middlewares
{
    public class ManejadorGlobalExcepciones(ILogger<ManejadorGlobalExcepciones> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, titulo, detalle) = exception switch
            {
                ValidationException => (StatusCodes.Status400BadRequest, "Error de la validacion", "Uno o mas campos no son validos."),
                ExcepcionReglaDeNegocio ex => (StatusCodes.Status400BadRequest, "Regla de negocio invalida", ex.Message),
                ExcepcionConflict ex => (StatusCodes.Status409Conflict, "Conflicto", ex.Message),
                ExcepcionNoExiste ex => (StatusCodes.Status404NotFound, "No existe elemento", ex.Message),
                _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor", "Ocurrio un error inesperado.")
            };

            if(status >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Error no controlado en {Metodo} {Ruta}", httpContext.Request.Method, httpContext.Request.Path);
            }
            else
            {
                logger.LogWarning("{Titulo}: {Mensaje}",titulo ,exception.Message);
            }


            ProblemDetails problema = exception is ValidationException validacion ? new ValidationProblemDetails(AgruparErrores(validacion))
            {
                Status = status,
                Title = titulo,
                Detail = detalle
            }
            : new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = detalle
            };
            
            httpContext.Response.StatusCode = status;

            await httpContext.Response.WriteAsJsonAsync(problema, problema.GetType(), cancellationToken);

            return true;
        }

        private static Dictionary<string, string[]> AgruparErrores(ValidationException excepcion) =>
            excepcion.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
    }
}
