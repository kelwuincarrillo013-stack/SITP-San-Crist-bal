using System.Text.Json;

namespace Core.Application.Services;

/// <summary>
/// Utilidad para volcar los deltas de cambio en la entidad AuditLog (Fase 2, teoría 3.5).
/// El JSON resultante se persiste en la columna nativa jsonb.
/// </summary>
public static class AuditLogger
{
    /// <summary>
    /// Construye un registro de auditoría. La IP se sanea porque la columna es de tipo
    /// inet: si llega un valor no interpretable se recurre a 127.0.0.1.
    /// </summary>
    public static Core.Domain.Entities.AuditLog Create(
        string entityName,
        string entityId,
        string action,
        object changes,
        string? ipAddress)
    {
        return new Core.Domain.Entities.AuditLog
        {
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            ChangesJson = JsonSerializer.Serialize(changes),
            IpAddress = SanitizeIp(ipAddress),
            CreatedAt = DateTime.UtcNow
        };
    }

    private static string SanitizeIp(string? ipAddress)
    {
        if (System.Net.IPAddress.TryParse(ipAddress, out _))
        {
            return ipAddress!;
        }

        return "127.0.0.1";
    }
}
