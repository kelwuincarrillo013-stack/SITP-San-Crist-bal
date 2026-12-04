using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

/// <summary>
/// Validación defensiva de la petición de login (Fase 3, teoría 3).
/// Va en Core.Application, fuera de los controladores: cero if en controllers.
/// </summary>
public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.CodigoUsuario)
            .NotEmpty().WithMessage("El código de usuario es obligatorio.")
            .MaximumLength(40).WithMessage("El código de usuario no puede exceder 40 caracteres.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres.");
    }
}
