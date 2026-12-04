using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Alerta de atasco o desvío reportada en ruta (Propuesta Sección 3.6).
/// Es el centro del flujo de desvío del Driver y del 403 hacia Passenger.
/// </summary>
public sealed class IncidenciaVial : BaseEntity
{
    /// <summary>Índice único natural: "INC-20261204-01".</summary>
    public string CodigoIncidencia { get; set; } = string.Empty;

    public Guid RutaAfectadaId { get; set; }

    /// <summary>Paradero que la unidad no podrá atender mientras dure el atasco.</summary>
    public Guid? ParaderoAfectadoId { get; set; }

    /// <summary>Usuario con rol Driver o Dispatcher que emite el aviso.</summary>
    public Guid ReportedByUserId { get; set; }

    /// <summary>DesvioPorAtasco, CierreVia o RetrasoOperativo.</summary>
    public TipoAlerta TipoAlerta { get; set; }

    public string Descripcion { get; set; } = string.Empty;
    public int MinutosRetrasoAdicional { get; set; }

    /// <summary>Reportada → Verificada → Resuelta.</summary>
    public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Reportada;

    public Guid? VerifiedByUserId { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
}
