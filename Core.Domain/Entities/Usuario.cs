using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Usuario del sistema. La contraseña se almacena siempre hasheada con salt:
/// jamás se persiste ni se expone en texto plano (Fase 3).
/// </summary>
public sealed class Usuario : BaseEntity
{
    public string CodigoUsuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;

    /// <summary>Rol RBAC. Se persiste como texto ("Admin", "Driver", ...).</summary>
    public RolUsuario Rol { get; set; } = RolUsuario.Passenger;

    /// <summary>Hash SHA-256/PBKDF2 de la contraseña. Nunca se devuelve en un DTO.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Salt aleatorio por usuario, evita ataques de tabla rainbow.</summary>
    public string PasswordSalt { get; set; } = string.Empty;

    public string? CodigoLicencia { get; set; }
    public Guid? RutaAsignadaId { get; set; }
    public bool Activo { get; set; } = true;
}
