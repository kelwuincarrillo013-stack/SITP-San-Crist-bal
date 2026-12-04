namespace Core.Domain.Enums;

/// <summary>
/// Flujo de estados del plan de viaje: Calculado → EnCurso → Completado, o Cancelado.
/// Fuente: Propuesta Sección 4, [Flujo de Planificación de Viaje].
/// </summary>
public enum EstadoPlanificacion
{
    /// <summary>El planificador devolvió una opción (origen ≠ destino, secuencia válida).</summary>
    Calculado = 0,

    /// <summary>El pasajero inició el trayecto (marca IniciadoAtUtc).</summary>
    EnCurso = 1,

    /// <summary>Trayecto finalizado (marca CompletedAtUtc; base del KPI MAPE).</summary>
    Completado = 2,

    /// <summary>El pasajero abortó el trayecto antes de completarlo.</summary>
    Cancelado = 3
}
