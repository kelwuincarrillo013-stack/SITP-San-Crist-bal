using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Domain.Entities;
using Core.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Core.Application.Services;

/// <summary>
/// Flujo de desvío por atasco (Fase 3 / Propuesta Sección 4):
/// Reportada → Verificada → Resuelta, reflejado además en el estado operativo
/// denormalizado de la ruta afectada.
/// </summary>
public sealed class IncidenciaService : IIncidenciaService
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CrearIncidenciaRequest> _validator;

    public IncidenciaService(
        IApplicationDbContext context,
        IValidator<CrearIncidenciaRequest> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<IReadOnlyList<IncidenciaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var incidencias = await _context.IncidenciasViales
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var reportantes = await _context.Usuarios
            .AsNoTracking()
            .ToDictionaryAsync(u => u.Id, u => u.CodigoUsuario, cancellationToken);

        return incidencias
            .Select(i => Map(i, reportantes.GetValueOrDefault(i.ReportedByUserId, "desconocido")))
            .ToList();
    }

    public async Task<IncidenciaDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var incidencia = await _context.IncidenciasViales
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la incidencia {id}.");

        var reportante = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == incidencia.ReportedByUserId)
            .Select(u => u.CodigoUsuario)
            .FirstOrDefaultAsync(cancellationToken) ?? "desconocido";

        return Map(incidencia, reportante);
    }

    public async Task<IncidenciaDto> ReportarAsync(
        CrearIncidenciaRequest request,
        Guid usuarioId,
        RolUsuario rol,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        // (3) Inspector de carga: forma del DTO.
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        // (4) Jefe de sala: estado real en BD.
        if (rol is not (RolUsuario.Driver or RolUsuario.Dispatcher))
        {
            throw new UnauthorizedAccessException(
                $"El rol {rol} no puede reportar incidencias viales.");
        }

        var ruta = await _context.RutasTransporte
            .FirstOrDefaultAsync(r => r.Id == request.RutaAfectadaId, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la ruta afectada {request.RutaAfectadaId}.");

        // Regla de la Propuesta: el Driver reporta sobre la línea que tiene asignada.
        if (rol == RolUsuario.Driver)
        {
            var asignada = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == usuarioId)
                .Select(u => u.RutaAsignadaId)
                .FirstOrDefaultAsync(cancellationToken);

            if (asignada is null || asignada != ruta.Id)
            {
                throw new InvalidOperationException(
                    "Un Driver solo puede reportar incidencias sobre la ruta que tiene asignada.");
            }
        }

        if (await _context.IncidenciasViales
                .AsNoTracking()
                .AnyAsync(i => i.CodigoIncidencia == request.CodigoIncidencia, cancellationToken))
        {
            throw new InvalidOperationException(
                $"Ya existe una incidencia con el código {request.CodigoIncidencia}.");
        }

        var incidencia = new IncidenciaVial
        {
            CodigoIncidencia = request.CodigoIncidencia.ToUpperInvariant(),
            RutaAfectadaId = ruta.Id,
            ParaderoAfectadoId = request.ParaderoAfectadoId,
            ReportedByUserId = usuarioId,
            TipoAlerta = request.TipoAlerta,
            Descripcion = request.Descripcion,
            MinutosRetrasoAdicional = request.MinutosRetrasoAdicional,
            Estado = EstadoIncidencia.Reportada
        };

        await _context.IncidenciasViales.AddAsync(incidencia, cancellationToken);

        // Se refleja el estado operativo en la ruta: desvío activo y retraso estimado.
        ruta.TieneIncidente = true;
        ruta.TipoAlertaActiva = request.TipoAlerta;
        ruta.MinutosRetraso = request.MinutosRetrasoAdicional;
        ruta.UpdatedAtUtc = DateTime.UtcNow;

        _context.AuditLogs.Add(AuditLogger.Create(
            nameof(IncidenciaVial),
            incidencia.Id.ToString(),
            "CREATE",
            new
            {
                incidencia.CodigoIncidencia,
                Ruta = ruta.CodigoRuta,
                incidencia.TipoAlerta,
                incidencia.MinutosRetrasoAdicional
            },
            ipAddress));

        await _context.SaveChangesAsync(cancellationToken);

        return Map(incidencia, "self");
    }

    public async Task<IncidenciaDto> VerificarAsync(
        Guid id,
        Guid verificadorId,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var incidencia = await _context.IncidenciasViales
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la incidencia {id}.");

        if (incidencia.Estado != EstadoIncidencia.Reportada)
        {
            throw new InvalidOperationException(
                $"Solo se puede verificar una incidencia en estado Reportada (actual: {incidencia.Estado}).");
        }

        incidencia.Estado = EstadoIncidencia.Verificada;
        incidencia.VerifiedByUserId = verificadorId;
        incidencia.VerifiedAtUtc = DateTime.UtcNow;
        incidencia.UpdatedAtUtc = DateTime.UtcNow;

        _context.AuditLogs.Add(AuditLogger.Create(
            nameof(IncidenciaVial),
            incidencia.Id.ToString(),
            "UPDATE",
            new { incidencia.Estado, VerificadoPor = verificadorId },
            ipAddress));

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<IncidenciaDto> ResolverAsync(
        Guid id,
        Guid resolutorId,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var incidencia = await _context.IncidenciasViales
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la incidencia {id}.");

        if (incidencia.Estado == EstadoIncidencia.Resuelta)
        {
            throw new InvalidOperationException("La incidencia ya fue resuelta.");
        }

        incidencia.Estado = EstadoIncidencia.Resuelta;
        incidencia.ResolvedAtUtc = DateTime.UtcNow;
        incidencia.UpdatedAtUtc = DateTime.UtcNow;

        // Se restablece el paso normal en la ruta afectada.
        var ruta = await _context.RutasTransporte
            .FirstOrDefaultAsync(r => r.Id == incidencia.RutaAfectadaId, cancellationToken);

        if (ruta is not null)
        {
            ruta.TieneIncidente = false;
            ruta.TipoAlertaActiva = null;
            ruta.MinutosRetraso = 0;
            ruta.UpdatedAtUtc = DateTime.UtcNow;
        }

        _context.AuditLogs.Add(AuditLogger.Create(
            nameof(IncidenciaVial),
            incidencia.Id.ToString(),
            "UPDATE",
            new { incidencia.Estado, ResueltoPor = resolutorId, Ruta = ruta?.CodigoRuta },
            ipAddress));

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    private static IncidenciaDto Map(IncidenciaVial i, string reportante) => new(
        i.Id,
        i.CodigoIncidencia,
        i.RutaAfectadaId,
        i.ParaderoAfectadoId,
        reportante,
        i.TipoAlerta.ToString(),
        i.Descripcion,
        i.MinutosRetrasoAdicional,
        i.Estado.ToString(),
        i.VerifiedByUserId,
        i.VerifiedAtUtc,
        i.ResolvedAtUtc,
        i.CreatedAtUtc);
}
