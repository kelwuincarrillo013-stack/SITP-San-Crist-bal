using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class IncidenciaVialConfiguration : IEntityTypeConfiguration<IncidenciaVial>
{
    public void Configure(EntityTypeBuilder<IncidenciaVial> builder)
    {
        builder.ToTable("incidencias_viales");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.CodigoIncidencia)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(i => i.CodigoIncidencia)
            .IsUnique();

        builder.Property(i => i.TipoAlerta)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(i => i.Descripcion)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(i => i.MinutosRetrasoAdicional)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(i => i.Estado)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue(EstadoIncidencia.Reportada);

        builder.HasOne<RutaTransporte>()
            .WithMany()
            .HasForeignKey(i => i.RutaAfectadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PuntoRed>()
            .WithMany()
            .HasForeignKey(i => i.ParaderoAfectadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(i => i.ReportedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(i => i.VerifiedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => new { i.RutaAfectadaId, i.Estado });

        builder.HasQueryFilter(i => !i.IsDeleted);
    }
}
