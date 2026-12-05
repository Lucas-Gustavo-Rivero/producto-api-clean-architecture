using FluentValidation;
using ProductoApi.Api.DTOs.Categoria;

namespace ProductoApi.Api.Validaciones.Categoria
{
    public sealed class ModificarCategoriaDtoValidador : AbstractValidator<ModificarCategoriaDto>
    {
        public ModificarCategoriaDtoValidador()
        {
            RuleFor(x => x.Nombre)
                .MaximumLength(200).WithMessage("El nombre de la categoria puede tener hasta 200 caracteres.")
                .NotEmpty().WithMessage("El nombre de la categoria es obligatiorio");

            RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripcion de la categoria puede tener hasta 500 caracteres");
        }
    }
}
