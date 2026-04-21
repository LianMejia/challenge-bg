using FluentValidation;
using ChallengeBG.Modules.Inventario.Bodegas.Api;

namespace ChallengeBG.Modules.Inventario.Bodegas.Validators;

public class CreateBodegaValidator : AbstractValidator<CreateBodegaDto>
{
    public CreateBodegaValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Direction)
            .NotEmpty().WithMessage("La direccion es requerida")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("La contraseña es requerida");
    }
}