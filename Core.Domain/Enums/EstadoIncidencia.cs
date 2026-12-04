namespace Core.Domain.Enums;

/// <summary>
/// Flujo de estados de una incidencia vial: Reportada → Verificada → Resuelta.
/// Fuente: Propuesta Sección 4, [Flujo de Incidencia Vial].
/// </summary>
public enum EstadoIncidencia
{
    /// <summary>Emitida por un Driver o Dispatcher; aún no verificada por Dispatcher/Admin.</summary>
    Reportada = 0,

    /// <summary>Verificada por Dispatcher/Admin; se recalculan tiempos de la ruta.</summary>
    Verificada = 1,

    /// <summary>Restablecido el paso normal (marca ResolvedAtUtc).</summary>
    Resuelta = 2
}
