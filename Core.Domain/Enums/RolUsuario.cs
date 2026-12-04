namespace Core.Domain.Enums;

/// <summary>
/// Roles del sistema (RBAC). Fuente: Propuesta Sección 2 y Fase 3.
/// Se persiste como texto en PostgreSQL mediante HasConversion&lt;string&gt;().
/// </summary>
public enum RolUsuario
{
    /// <summary>Acceso total: catálogos, incidencias, auditoría y Dashboard KPI.</summary>
    Admin = 0,

    /// <summary>Gestor de Operaciones / Línea: frecuencias, tramos y desvíos de sus líneas.</summary>
    Dispatcher = 1,

    /// <summary>Módulo Operativo del Conductor: reporta desvíos por atasco en su ruta.</summary>
    Driver = 2,

    /// <summary>Ciudadano: consulta pública y planificador de viajes. Sin mutaciones.</summary>
    Passenger = 3
}
