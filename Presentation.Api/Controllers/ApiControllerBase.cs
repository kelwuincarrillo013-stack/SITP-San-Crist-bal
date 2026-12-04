using Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Api.Controllers;

/// <summary>
/// Base de los controladores: expone la identidad extraída del JWT
/// (claim de rol) para que los servicios trabajen con el usuario autenticado.
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Identificador del usuario autenticado (claim NameIdentifier).</summary>
    protected Guid CurrentUserId =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : Guid.Empty;

    /// <summary>Rol RBAC del usuario autenticado (claim Role).</summary>
    protected RolUsuario CurrentRole =>
        Enum.TryParse<RolUsuario>(User.FindFirstValue(ClaimTypes.Role), out var role)
            ? role
            : RolUsuario.Passenger;

    /// <summary>IP de origen de la petición, registrada en la columna inet de AuditLog.</summary>
    protected string? ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString();
}
