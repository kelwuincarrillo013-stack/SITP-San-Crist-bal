namespace Core.Domain.Enums;

/// <summary>
/// Red jerarquizada de rutas del SITP adaptada a San Cristóbal.
/// Fuente: Propuesta Sección 3, entidad RutaTransporte.
/// </summary>
public enum TipoServicio
{
    /// <summary>Eje troncal de alta demanda (ej. T01-PARAMILLO).</summary>
    Troncal = 0,

    /// <summary>Alimenta hacia los troncales desde sectores periféricos (ej. A03-TARIBA).</summary>
    Alimentadora = 1,

    /// <summary>Conecta puntos secundarios sin pasar por troncales (ej. C02-CONCORDIA).</summary>
    Complementaria = 2,

    /// <summary>Conurbación con el área metropolitana (Táriba, Palmira, Capacho).</summary>
    Suburbana = 3
}
