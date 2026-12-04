using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers;

/// <summary>
/// Catálogos de consulta: puntos de la red, franjas horarias y usuarios.
/// La lista de usuarios es sensible y queda restringida a Admin y Dispatcher.
/// </summary>
[Route("api/v1/catalogo")]
[Authorize]
public sealed class CatalogoController : ApiControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public CatalogoController(ICatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    /// <summary>Paraderos y estaciones de transferencia georreferenciados.</summary>
    [HttpGet("puntos")]
    [ProducesResponseType(typeof(IReadOnlyList<PuntoRedDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PuntoRedDto>>> GetPuntos(CancellationToken cancellationToken)
        => Ok(await _catalogoService.GetPuntosAsync(cancellationToken));

    /// <summary>Franjas horarias con su factor de variabilidad por tráfico.</summary>
    [HttpGet("franjas")]
    [ProducesResponseType(typeof(IReadOnlyList<FranjaHorariaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FranjaHorariaDto>>> GetFranjas(CancellationToken cancellationToken)
        => Ok(await _catalogoService.GetFranjasAsync(cancellationToken));

    /// <summary>Usuarios del sistema (sin credenciales). Admin o Dispatcher.</summary>
    [HttpGet("usuarios")]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> GetUsuarios(CancellationToken cancellationToken)
        => Ok(await _catalogoService.GetUsuariosAsync(cancellationToken));
}
