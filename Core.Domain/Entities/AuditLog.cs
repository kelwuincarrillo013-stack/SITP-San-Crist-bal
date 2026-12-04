namespace Core.Domain.Entities;

/// <summary>
/// Registro de auditoría transaccional append-only (Fase 2, teoría 3.5).
/// No hereda de BaseEntity: usa clave BIGINT identity para máximo rendimiento
/// de inserción y almacena deltas en JSONB e IP en inet nativos de PostgreSQL 15.
/// </summary>
public sealed class AuditLog
{
    /// <summary>BIGINT identity: la tabla es de inserción intensiva (append-only).</summary>
    public long Id { get; set; }

    /// <summary>Tabla afectada, ej. "RutaTransporte".</summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>Clave primaria de la fila afectada, en texto.</summary>
    public string EntityId { get; set; } = string.Empty;

    /// <summary>CREATE, UPDATE o DELETE.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Delta de cambios serializado; columna nativa jsonb (indexable con GIN).</summary>
    public string ChangesJson { get; set; } = string.Empty;

    /// <summary>IP de origen de la petición; columna nativa inet (IPv4/IPv6).</summary>
    public string IpAddress { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
