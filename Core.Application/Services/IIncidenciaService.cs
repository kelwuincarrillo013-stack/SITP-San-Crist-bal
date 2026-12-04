using Core.Application.Dtos;
using Core.Domain.Enums;

namespace Core.Application.Services;

public interface IIncidenciaService
{
    Task<IReadOnlyList<IncidenciaDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IncidenciaDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reporte de desvío/incidencia. Solo Driver o Dispatcher pueden emitirlo;
    /// el Passenger queda en 403 en la capa de autorización (RBAC).
    /// </summary>
    Task<IncidenciaDto> ReportarAsync(
        CrearIncidenciaRequest request,
        Guid usuarioId,
        RolUsuario rol,
        string? ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>Verificación por Dispatcher/Admin: recalcula tiempos de la ruta.</summary>
    Task<IncidenciaDto> VerificarAsync(
        Guid id,
        Guid verificadorId,
        string? ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>Cierre por Dispatcher/Admin: restablece el paso normal.</summary>
    Task<IncidenciaDto> ResolverAsync(
        Guid id,
        Guid resolutorId,
        string? ipAddress,
        CancellationToken cancellationToken = default);
}
