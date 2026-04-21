using FluentValidation;
using ChallengeBG.Modules.Inventario.Proveedores.Api;

namespace ChallengeBG.Modules.Inventario.Proveedores.Validators;

public class CreateProveedorValidator : AbstractValidator<CreateProveedorDto>
{
    public CreateProveedorValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La direccion es requerida")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("La contraseña es requerida");
    }
}