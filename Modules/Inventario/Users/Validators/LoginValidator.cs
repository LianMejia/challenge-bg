// Modules/Seguridad/Users/Validators/LoginValidator.cs
using FluentValidation;
using ChallengeBG.Modules.Users.Api;

namespace ChallengeBG.Modules.Users.Validators;

public class LoginValidator : AbstractValidator<LoginRequestDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario es requerido")
            .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres")
            .MaximumLength(50).WithMessage("El nombre de usuario no puede exceder los 50 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(4).WithMessage("La contraseña debe tener al menos 4 caracteres");
    }
}