using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

/// <summary>
/// Validación del reporte de desvío/incidencia. El servicio valida además
/// que la ruta exista y que el emisor tenga rol Driver o Dispatcher (estado en BD).
/// </summary>
public sealed class CrearIncidenciaValidator : AbstractValidator<CrearIncidenciaRequest>
{
    public CrearIncidenciaValidator()
    {
        RuleFor(x => x.CodigoIncidencia)
            .NotEmpty().WithMessage("El código de incidencia es obligatorio.")
            .MaximumLength(40).WithMessage("El código de incidencia no puede exceder 40 caracteres.");

        RuleFor(x => x.RutaAfectadaId)
            .NotEmpty().WithMessage("Debe indicar la ruta afectada.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción del atasco o desvío es obligatoria.")
            .MinimumLength(10).WithMessage("Describa el incidente con al menos 10 caracteres.")
            .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres.");

        RuleFor(x => x.MinutosRetrasoAdicional)
            .GreaterThanOrEqualTo(0).WithMessage("Los minutos de retraso adicional no pueden ser negativos.")
            .LessThanOrEqualTo(240).WithMessage("El retraso adicional no puede superar 240 minutos.");
    }
}
