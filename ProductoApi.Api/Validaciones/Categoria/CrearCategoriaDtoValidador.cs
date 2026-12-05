using FluentValidation;
using ProductoApi.Api.DTOs.Categoria;

namespace ProductoApi.Api.Validaciones.Categoria
{
    internal sealed class CrearCategoriaDtoValidador:AbstractValidator<CrearCategoriaDto>
    {
        public CrearCategoriaDtoValidador()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(200).WithMessage("El nombre puede tener 200 caracteres.");

            RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripcion es obligatoria.");
        }
    }
}
