namespace Core.Domain.Enums;

/// <summary>
/// Tipo de alerta operativa reportada por un Driver o Dispatcher.
/// Fuente: Propuesta Sección 3, entidad IncidenciaVial.
/// </summary>
public enum TipoAlerta
{
    /// <summary>Desvío temporal por atasco en la vía transitada.</summary>
    DesvioPorAtasco = 0,

    /// <summary>Cierre total o parcial de la vía.</summary>
    CierreVia = 1,

    /// <summary>Retraso operativo sin desvío de recorrido.</summary>
    RetrasoOperativo = 2
}
