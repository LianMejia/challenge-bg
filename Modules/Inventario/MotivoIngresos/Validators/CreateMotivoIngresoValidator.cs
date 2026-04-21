using FluentValidation;
using ChallengeBG.Modules.Inventario.MotivoIngresos.Api;

namespace ChallengeBG.Modules.Inventario.MotivoIngresos.Validators;

public class CreateMotivoIngresoValidator : AbstractValidator<CreateMotivoIngresoDto>
{
    public CreateMotivoIngresoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripcion es requerida")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El codigo es requerida");
    }
}