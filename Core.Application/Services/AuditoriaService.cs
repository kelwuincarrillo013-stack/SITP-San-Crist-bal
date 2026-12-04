using Core.Application.Dtos;
using Core.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.Application.Services;

/// <summary>
/// Lectura de la bitácora transaccional (AuditLog). De solo lectura y sin seguimiento.
/// </summary>
public sealed class AuditoriaService : IAuditoriaService
{
    private readonly IApplicationDbContext _context;

    public AuditoriaService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var registros = await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(500)
            .ToListAsync(cancellationToken);

        return registros.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetByEntityAsync(
        string entityName,
        CancellationToken cancellationToken = default)
    {
        var registros = await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.EntityName == entityName)
            .OrderByDescending(a => a.CreatedAt)
            .Take(500)
            .ToListAsync(cancellationToken);

        return registros.Select(Map).ToList();
    }

    private static AuditLogDto Map(Core.Domain.Entities.AuditLog a) => new(
        a.Id,
        a.EntityName,
        a.EntityId,
        a.Action,
        a.ChangesJson,
        a.IpAddress,
        a.CreatedAt);
}
