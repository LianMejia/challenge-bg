using FluentValidation;
using ChallengeBG.Modules.Inventario.IngresoProductos.Api;

namespace ChallengeBG.Modules.Inventario.IngresoProductos.Validators;

public class CreateIngresoProductoValidator : AbstractValidator<CreateIngresoProductoDto>
{
    public CreateIngresoProductoValidator()
    {
        RuleFor(x => x.Observation)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");
    }
}