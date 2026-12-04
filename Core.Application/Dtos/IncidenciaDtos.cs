using Core.Domain.Enums;

namespace Core.Application.Dtos;

/// <summary>Vista de una incidencia vial / alerta de desvío.</summary>
public sealed record IncidenciaDto(
    Guid Id,
    string CodigoIncidencia,
    Guid RutaAfectadaId,
    Guid? ParaderoAfectadoId,
    string ReportadoPor,
    string TipoAlerta,
    string Descripcion,
    int MinutosRetrasoAdicional,
    string Estado,
    Guid? VerifiedByUserId,
    DateTime? VerifiedAtUtc,
    DateTime? ResolvedAtUtc,
    DateTime CreatedAtUtc);

/// <summary>
/// Reporte de desvío emitido por un Driver o Dispatcher sobre su ruta activa.
/// Validado por CrearIncidenciaValidator: descripción obligatoria y retraso no negativo.
/// </summary>
public sealed record CrearIncidenciaRequest(
    string CodigoIncidencia,
    Guid RutaAfectadaId,
    Guid? ParaderoAfectadoId,
    TipoAlerta TipoAlerta,
    string Descripcion,
    int MinutosRetrasoAdicional);
