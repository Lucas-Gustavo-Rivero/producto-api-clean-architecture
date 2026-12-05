using FluentValidation;
using ProductoApi.Api.DTOs.Producto;

namespace ProductoApi.Api.Validaciones.Producto
{
    public class AjustarProductoDtoValidador: AbstractValidator<AjustarProductoDto>
    {
        public AjustarProductoDtoValidador()
        {
            RuleFor(x => x.Delta)
                .NotEqual(0).WithMessage("El delta no puede ser cero.");
                
        }
    }
}
