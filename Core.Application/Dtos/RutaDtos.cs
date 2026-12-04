using Core.Domain.Enums;

namespace Core.Application.Dtos;

/// <summary>Vista pública de una línea de transporte.</summary>
public sealed record RutaDto(
    Guid Id,
    string CodigoRuta,
    string NombreComercial,
    string TipoServicio,
    decimal TarifaBase,
    int FrecuenciaMinutos,
    bool Activa,
    bool TieneIncidente,
    string? TipoAlertaActiva,
    int MinutosRetraso,
    Guid? RutaAlternativaId);

/// <summary>Alta de línea. Validado por CrearRutaValidator (FluentValidation).</summary>
public sealed record CrearRutaRequest(
    string CodigoRuta,
    string NombreComercial,
    TipoServicio TipoServicio,
    decimal TarifaBase,
    int FrecuenciaMinutos);

/// <summary>Modificación de línea existente. Solo Admin / Dispatcher.</summary>
public sealed record ActualizarRutaRequest(
    string NombreComercial,
    decimal TarifaBase,
    int FrecuenciaMinutos,
    bool Activa);
