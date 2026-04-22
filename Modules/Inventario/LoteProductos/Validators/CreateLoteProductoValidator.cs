using FluentValidation;
using ChallengeBG.Modules.Inventario.LoteProductos.Api;

namespace ChallengeBG.Modules.Inventario.LoteProductos.Validators;

public class CreateLoteProductoValidator : AbstractValidator<CreateLoteProductoDto>
{
    public CreateLoteProductoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripcion es requerida")
            .MinimumLength(3).WithMessage("Minimo 3 caracteres");

        RuleFor(x => x.Precio)
            .NotEmpty().WithMessage("El precio es requerido");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El codigo es requerido");

        RuleFor(x => x.ProductoId)
            .GreaterThan(0)
            .WithMessage("ProductoId es requerido");
        
        RuleFor(x => x.ProveedorId)
            .GreaterThan(0)
            .WithMessage("ProveedorId es requerido");
    }
}