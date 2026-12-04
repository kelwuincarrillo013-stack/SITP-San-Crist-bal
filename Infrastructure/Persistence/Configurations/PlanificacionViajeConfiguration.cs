using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PlanificacionViajeConfiguration : IEntityTypeConfiguration<PlanificacionViaje>
{
    public void Configure(EntityTypeBuilder<PlanificacionViaje> builder)
    {
        builder.ToTable(
            "planificaciones_viaje",
            t =>
            {
                // Un viaje nunca puede empezar y terminar en el mismo paradero.
                t.HasCheckConstraint(
                    "ck_planificacion_origen_distinto_destino",
                    "\"ParaderoOrigenId\" <> \"ParaderoDestinoId\"");
            });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CodigoTicketConsulta)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(p => p.CodigoTicketConsulta)
            .IsUnique();

        builder.Property(p => p.TiempoEstimadoTotalMin)
            .IsRequired();

        builder.Property(p => p.CostoTotalTarifa)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.Estado)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue(EstadoPlanificacion.Calculado);

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PuntoRed>()
            .WithMany()
            .HasForeignKey(p => p.ParaderoOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PuntoRed>()
            .WithMany()
            .HasForeignKey(p => p.ParaderoDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<RutaTransporte>()
            .WithMany()
            .HasForeignKey(p => p.RutaAsignadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FranjaHoraria>()
            .WithMany()
            .HasForeignKey(p => p.FranjaHorariaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
