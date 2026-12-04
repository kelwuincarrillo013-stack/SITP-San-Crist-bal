namespace Core.Domain.Entities;

/// <summary>
/// Ventana horaria con factor de variabilidad por tráfico (Propuesta Sección 3.3).
/// Sustenta el cálculo de tiempos estimados y el KPI MAPE por franja.
/// </summary>
public sealed class FranjaHoraria : BaseEntity
{
    /// <summary>Índice único natural: "PICO-AM", "VALLE-MD", "PICO-PM", "NOCTURNA".</summary>
    public string CodigoFranja { get; set; } = string.Empty;

    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }

    /// <summary>Ej. 1.35 equivale a un 35% adicional sobre el tiempo base.</summary>
    public decimal FactorMultiplicadorTrafico { get; set; }
}
