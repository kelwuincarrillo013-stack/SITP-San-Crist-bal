using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Línea formal de transporte dentro de la red de San Cristóbal.
/// </summary>
public sealed class RutaTransporte : BaseEntity
{
    public string CodigoRuta { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;

    /// <summary>Troncal, Alimentadora, Complementaria o Suburbana.</summary>
    public TipoServicio TipoServicio { get; set; } = TipoServicio.Troncal;

    public decimal TarifaBase { get; set; }
    public int FrecuenciaMinutos { get; set; }
    public bool Activa { get; set; } = true;

    // Estado operativo denormalizado: se refleja al crear/resolver una IncidenciaVial.
    public bool TieneIncidente { get; set; }
    public TipoAlerta? TipoAlertaActiva { get; set; }
    public int MinutosRetraso { get; set; }

    /// <summary>Ruta a la que se desvían las unidades mientras dure la incidencia.</summary>
    public Guid? RutaAlternativaId { get; set; }
}
