using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers;

/// <summary>
/// Catálogo maestro de líneas. Matriz RBAC (Fase 3 / Propuesta Sección 2):
/// cualquier rol autenticado consulta; Dispatcher y Admin crean y editan;
/// solo Admin elimina.
/// </summary>
[Route("api/v1/rutas")]
[Authorize]
public sealed class RutasController : ApiControllerBase
{
    private readonly IRutaService _rutaService;

    public RutasController(IRutaService rutaService)
    {
        _rutaService = rutaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RutaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RutaDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _rutaService.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RutaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RutaDto>> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await _rutaService.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(RutaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RutaDto>> Create(
        [FromBody] CrearRutaRequest request,
        CancellationToken cancellationToken)
    {
        var creada = await _rutaService.CreateAsync(request, ClientIp, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(RutaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RutaDto>> Update(
        Guid id,
        [FromBody] ActualizarRutaRequest request,
        CancellationToken cancellationToken)
        => Ok(await _rutaService.UpdateAsync(id, request, ClientIp, cancellationToken));

    /// <summary>Solo Admin puede eliminar; un Driver o Dispatcher recibe 403.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _rutaService.DeleteAsync(id, ClientIp, cancellationToken);
        return NoContent();
    }
}
