using FluentValidation;
using ProductoApi.Api.DTOs.Producto;

namespace ProductoApi.Api.Validaciones.Producto
{
    public class FiltroProductoPaginadoValidador: AbstractValidator<FiltroProductoPaginado>
    {
        private const int TamPagMax = 100;
        public FiltroProductoPaginadoValidador()
        {
            RuleFor(x => x.NumeroPagina)
                .GreaterThan(0).WithMessage("El numero de pagina tiene que ser mayor a cero.");

            RuleFor(x => x.TamPagina)
                .InclusiveBetween(1, TamPagMax).WithMessage($"El tamaño de pagina debe de estar entre 1 y {TamPagMax}.");

            RuleFor(x => x.NombreProducto)
                .MaximumLength(200).WithMessage("El nombre del producto puede tener hasta 200 caracteres.");

            RuleFor(x => x.NombreCategoria)
                .MaximumLength(200).WithMessage("El nombre de la categoria puede tener hasta 200 caracteres");

            RuleFor(x => x.PrecioMin)
                .GreaterThan(0).WithMessage("El precio minimo tiene que ser positivo.");

            RuleFor(x => x.PrecioMax)
                .GreaterThan(0).WithMessage("El precio maximo tiene que ser positivo.");

            RuleFor(x => x)
                .Must(x => !x.PrecioMax.HasValue || !x.PrecioMin.HasValue || x.PrecioMax.Value >= x.PrecioMin.Value)
                .WithName("Precio Max")
                .OverridePropertyName("PrecioMax")
                .WithMessage("El precio maximo no puede ser menor que el precio minimo.");
        }
    }
}
