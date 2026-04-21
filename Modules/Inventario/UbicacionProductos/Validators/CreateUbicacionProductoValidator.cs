using FluentValidation;
using ChallengeBG.Modules.Inventario.UbicacionProductos.Api;

namespace ChallengeBG.Modules.Inventario.UbicacionProductos.Validators;

public class CreateUbicacionProductoValidator : AbstractValidator<CreateUbicacionProductoDto>
{
    public CreateUbicacionProductoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("La contraseña es requerida");

        RuleFor(x => x.BodegaId)
            .GreaterThan(0)
            .WithMessage("BodegaId es requerido");
    }
}