using FluentValidation;
using ChallengeBG.Modules.Inventario.Productos.Api;

namespace ChallengeBG.Modules.Inventario.Productos.Validators;

public class CreateProductoValidator : AbstractValidator<CreateProductoDto>
{
    public CreateProductoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripcion es requerida")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El codigo es requerido");

        RuleFor(x => x.CategoriaProductoId)
            .GreaterThan(0)
            .WithMessage("CategoriaProductoId es requerido");
    }
}