using FluentValidation;
using ProductoApi.Api.DTOs.Producto;

namespace ProductoApi.Api.Validaciones.Producto
{
    public class ModificarProductoDtoValidador: AbstractValidator<ModificarProductoDto>
    {
        public ModificarProductoDtoValidador()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(200).WithMessage("El nombre puede tener hasta 200 caracteres.");

            RuleFor(x => x.Precio)
                .GreaterThan(0).WithMessage("El precio debe ser positivo.");

            RuleFor(x => x.Moneda)
                .NotEmpty().WithMessage("El campo Moneda es obligatorio.")
                .Length(3).WithMessage("El campo Moneda solo acepta 3 caracteres.");

            RuleFor(x => x.StockActual)
                .GreaterThanOrEqualTo(0).WithMessage("El stock inicial tiene que ser cero o positivo.");

            RuleFor(x => x.StockMinimo)
                .GreaterThanOrEqualTo(0).WithMessage("El stock minimo tiene que ser cero o positivo");

            RuleFor(x => x.Activo)
                .NotNull();

            RuleFor(x => x.CategoriaId)
                .NotEmpty().WithMessage("El campo categoriaId es obligatorio.");
        }
    }
}
