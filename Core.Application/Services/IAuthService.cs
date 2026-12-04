using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IAuthService
{
    /// <summary>
    /// Valida credenciales contra el hash almacenado y emite un JWT firmado (HS256).
    /// Lanza UnauthorizedAccessException (401) si las credenciales no coinciden.
    /// </summary>
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
