namespace Core.Application.Dtos;

/// <summary>
/// Registro de auditoría expuesto solo al rol Admin.
/// Se incluye la IP de origen (columna inet) para trazabilidad forense.
/// </summary>
public sealed record AuditLogDto(
    long Id,
    string EntityName,
    string EntityId,
    string Action,
    string ChangesJson,
    string IpAddress,
    DateTime CreatedAt);

/// <summary>Punto de la red georreferenciado (paradero o estación de transferencia).</summary>
public sealed record PuntoRedDto(
    Guid Id,
    string CodigoPunto,
    string Nombre,
    decimal Latitud,
    decimal Longitud,
    string TipoPunto,
    string? ZonaSector,
    bool? PermiteTransbordo,
    int? CapacidadAndenes,
    bool? TieneControlManual);

/// <summary>Ventana horaria con su factor de variabilidad por tráfico.</summary>
public sealed record FranjaHorariaDto(
    Guid Id,
    string CodigoFranja,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    decimal FactorMultiplicadorTrafico);
