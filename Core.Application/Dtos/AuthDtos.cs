namespace Core.Application.Dtos;

/// <summary>Credenciales de acceso. Nunca viaja en claro hacia la BD, solo al verificador.</summary>
public sealed record LoginRequest(
    string CodigoUsuario,
    string Password);

/// <summary>Respuesta del login: JWT firmado (HS256) + identidad del usuario.</summary>
public sealed record AuthResponse(
    string Token,
    string CodigoUsuario,
    string NombreCompleto,
    string Rol,
    DateTime ExpiresAtUtc);

/// <summary>
/// Proyección pública de un usuario. No incluye PasswordHash ni PasswordSalt:
/// las credenciales jamás salen en un DTO (Fase 3, checklist).
/// </summary>
public sealed record UsuarioDto(
    Guid Id,
    string CodigoUsuario,
    string NombreCompleto,
    string Rol,
    string? CodigoLicencia,
    Guid? RutaAsignadaId,
    bool Activo,
    DateTime CreatedAtUtc);
