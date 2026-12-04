using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Application.Services;

/// <summary>
/// Catálogo de líneas. Combina la doble validación de Fase 3:
/// FluentValidation para la forma del DTO y este servicio para el estado en BD
/// (códigos duplicados, existencia de la entidad).
/// </summary>
public sealed class RutaService : IRutaService
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CrearRutaRequest> _crearValidator;
    private readonly IValidator<ActualizarRutaRequest> _actualizarValidator;

    public RutaService(
        IApplicationDbContext context,
        IValidator<CrearRutaRequest> crearValidator,
        IValidator<ActualizarRutaRequest> actualizarValidator)
    {
        _context = context;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
    }

    public async Task<IReadOnlyList<RutaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rutas = await _context.RutasTransporte
            .AsNoTracking()
            .OrderBy(r => r.CodigoRuta)
            .ToListAsync(cancellationToken);

        return rutas.Select(Map).ToList();
    }

    public async Task<RutaDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ruta = await _context.RutasTransporte
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return ruta is null
            ? throw new KeyNotFoundException($"No existe una ruta con identificador {id}.")
            : Map(ruta);
    }

    public async Task<RutaDto> CreateAsync(
        CrearRutaRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await _crearValidator.ValidateAndThrowAsync(request, cancellationToken);

        // Estado en BD: el código debe ser único.
        var duplicada = await _context.RutasTransporte
            .AsNoTracking()
            .AnyAsync(r => r.CodigoRuta == request.CodigoRuta, cancellationToken);

        if (duplicada)
        {
            throw new InvalidOperationException($"Ya existe una ruta con el código {request.CodigoRuta}.");
        }

        var ruta = new RutaTransporte
        {
            CodigoRuta = request.CodigoRuta.ToUpperInvariant(),
            NombreComercial = request.NombreComercial,
            TipoServicio = request.TipoServicio,
            TarifaBase = request.TarifaBase,
            FrecuenciaMinutos = request.FrecuenciaMinutos,
            Activa = true
        };

        await _context.RutasTransporte.AddAsync(ruta, cancellationToken);
        _context.AuditLogs.Add(AuditLogger.Create(
            nameof(RutaTransporte),
            ruta.Id.ToString(),
            "CREATE",
            new { ruta.CodigoRuta, ruta.NombreComercial, ruta.TipoServicio, ruta.TarifaBase, ruta.FrecuenciaMinutos },
            ipAddress));

        await _context.SaveChangesAsync(cancellationToken);

        return Map(ruta);
    }

    public async Task<RutaDto> UpdateAsync(
        Guid id,
        ActualizarRutaRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await _actualizarValidator.ValidateAndThrowAsync(request, cancellationToken);

        var ruta = await _context.RutasTransporte
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe una ruta con identificador {id}.");

        ruta.NombreComercial = request.NombreComercial;
        ruta.TarifaBase = request.TarifaBase;
        ruta.FrecuenciaMinutos = request.FrecuenciaMinutos;
        ruta.Activa = request.Activa;
        ruta.UpdatedAtUtc = DateTime.UtcNow;

        _context.AuditLogs.Add(AuditLogger.Create(
            nameof(RutaTransporte),
            ruta.Id.ToString(),
            "UPDATE",
            new { ruta.NombreComercial, ruta.TarifaBase, ruta.FrecuenciaMinutos, ruta.Activa },
            ipAddress));

        await _context.SaveChangesAsync(cancellationToken);

        return Map(ruta);
    }

    public async Task DeleteAsync(Guid id, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var ruta = await _context.RutasTransporte
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe una ruta con identificador {id}.");

        var activa = await _context.IncidenciasViales
            .AsNoTracking()
            .AnyAsync(
                i => i.RutaAfectadaId == id && i.Estado != Core.Domain.Enums.EstadoIncidencia.Resuelta,
                cancellationToken);

        if (activa)
        {
            throw new InvalidOperationException(
                "No se puede eliminar una ruta con incidencias sin resolver. Resuélvalas primero.");
        }

        // Borrado lógico: nunca se elimina la fila.
        ruta.IsDeleted = true;
        ruta.UpdatedAtUtc = DateTime.UtcNow;

        _context.AuditLogs.Add(AuditLogger.Create(
            nameof(RutaTransporte),
            ruta.Id.ToString(),
            "DELETE",
            new { ruta.CodigoRuta, Motivo = "Borrado lógico" },
            ipAddress));

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static RutaDto Map(RutaTransporte ruta) => new(
        ruta.Id,
        ruta.CodigoRuta,
        ruta.NombreComercial,
        ruta.TipoServicio.ToString(),
        ruta.TarifaBase,
        ruta.FrecuenciaMinutos,
        ruta.Activa,
        ruta.TieneIncidente,
        ruta.TipoAlertaActiva?.ToString(),
        ruta.MinutosRetraso,
        ruta.RutaAlternativaId);
}
