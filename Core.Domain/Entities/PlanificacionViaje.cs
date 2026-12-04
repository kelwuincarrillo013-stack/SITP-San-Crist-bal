using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Registro de una consulta al planificador origen-destino y del trayecto asociado
/// (Propuesta Sección 3.5). Sustenta los KPIs de tiempo real.
/// </summary>
public sealed class PlanificacionViaje : BaseEntity
{
    /// <summary>Índice único natural: "TRIP-20261204-0001".</summary>
    public string CodigoTicketConsulta { get; set; } = string.Empty;

    public Guid UsuarioId { get; set; }
    public Guid ParaderoOrigenId { get; set; }
    public Guid ParaderoDestinoId { get; set; }
    public Guid RutaAsignadaId { get; set; }
    public Guid FranjaHorariaId { get; set; }

    public int TiempoEstimadoTotalMin { get; set; }
    public decimal CostoTotalTarifa { get; set; }

    /// <summary>Calculado → EnCurso → Completado | Cancelado.</summary>
    public EstadoPlanificacion Estado { get; set; } = EstadoPlanificacion.Calculado;

    public DateTime? IniciadoAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}
