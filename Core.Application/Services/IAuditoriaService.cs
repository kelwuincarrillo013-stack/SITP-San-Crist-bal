using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IAuditoriaService
{
    /// <summary>Bitácora completa. El controlador la restringe al rol Admin.</summary>
    Task<IReadOnlyList<AuditLogDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Actividad registrada para una entidad concreta.</summary>
    Task<IReadOnlyList<AuditLogDto>> GetByEntityAsync(string entityName, CancellationToken cancellationToken = default);
}
