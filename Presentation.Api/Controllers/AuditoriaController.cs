using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers;

/// <summary>
/// Bitácora transaccional (AuditLog). Acceso exclusivo del rol Admin,
/// conforme a la matriz de permisos de la Propuesta Sección 2.
/// </summary>
[Route("api/v1/auditoria")]
[Authorize(Roles = "Admin")]
public sealed class AuditoriaController : ApiControllerBase
{
    private readonly IAuditoriaService _auditoriaService;

    public AuditoriaController(IAuditoriaService auditoriaService)
    {
        _auditoriaService = auditoriaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _auditoriaService.GetAllAsync(cancellationToken));

    [HttpGet("entidad/{entityName}")]
    [ProducesResponseType(typeof(IReadOnlyList<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetByEntity(
        string entityName,
        CancellationToken cancellationToken)
        => Ok(await _auditoriaService.GetByEntityAsync(entityName, cancellationToken));
}
