using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

/// <summary>
/// Reglas de forma para el alta de una línea. El servicio se encarga además de
/// validar el estado en BD (duplicados), conforme a la doble validación de Fase 3.
/// </summary>
public sealed class CrearRutaValidator : AbstractValidator<CrearRutaRequest>
{
    public CrearRutaValidator()
    {
        RuleFor(x => x.CodigoRuta)
            .NotEmpty().WithMessage("El código de ruta es obligatorio.")
            .MaximumLength(40).WithMessage("El código de ruta no puede exceder 40 caracteres.")
            .Matches(@"^[A-Z0-9\-]+$")
                .WithMessage("El código de ruta solo puede contener mayúsculas, números y guiones (ej. T01-PARAMILLO).");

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
