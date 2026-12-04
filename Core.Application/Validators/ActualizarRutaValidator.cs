using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

/// <summary>Modificación de línea: tarifa y frecuencia siempre positivas.</summary>
public sealed class ActualizarRutaValidator : AbstractValidator<ActualizarRutaRequest>
{
    public ActualizarRutaValidator()
    {
        RuleFor(x => x.NombreComercial)
            .NotEmpty().WithMessage("El nombre comercial es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre comercial no puede exceder 150 caracteres.");

        RuleFor(x => x.TarifaBase)
            .GreaterThan(0).WithMessage("La tarifa base debe ser mayor a 0.");

        RuleFor(x => x.FrecuenciaMinutos)
            .GreaterThan(0).WithMessage("La frecuencia de despacho debe ser mayor a 0 minutos.")
            .LessThanOrEqualTo(180).WithMessage("La frecuencia no puede superar 180 minutos.");
    }
}
