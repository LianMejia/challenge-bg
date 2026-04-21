using FluentValidation;
using ChallengeBG.Modules.Inventario.CategoriaProductos.Api;

namespace ChallengeBG.Modules.Inventario.CategoriaProductos.Validators;

public class CreateCategoriaProductoValidator : AbstractValidator<CreateCategoriaProductoDto>
{
    public CreateCategoriaProductoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("La contraseña es requerida");
    }
}