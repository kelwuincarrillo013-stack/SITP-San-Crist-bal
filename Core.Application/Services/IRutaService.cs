using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IRutaService
{
    Task<IReadOnlyList<RutaDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RutaDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RutaDto> CreateAsync(CrearRutaRequest request, string? ipAddress, CancellationToken cancellationToken = default);
    Task<RutaDto> UpdateAsync(Guid id, ActualizarRutaRequest request, string? ipAddress, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string? ipAddress, CancellationToken cancellationToken = default);
}
