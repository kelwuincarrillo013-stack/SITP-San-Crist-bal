using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Application.Persistence;

/// <summary>
/// Frontera de persistencia consumida por los servicios de aplicación.
/// Infrastructure implementa esta interfaz con EF Core 10 + PostgreSQL 15,
/// de modo que Core.Application no conoce el proveedor (DIP).
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Usuario> Usuarios { get; }
    DbSet<PuntoRed> PuntosRed { get; }
    DbSet<RutaTransporte> RutasTransporte { get; }
    DbSet<TramoRuta> TramosRuta { get; }
    DbSet<FranjaHoraria> FranjasHorarias { get; }
    DbSet<PlanificacionViaje> PlanificacionesViaje { get; }
    DbSet<IncidenciaVial> IncidenciasViales { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
