using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class RutaTransporteConfiguration : IEntityTypeConfiguration<RutaTransporte>
{
    public void Configure(EntityTypeBuilder<RutaTransporte> builder)
    {
        builder.ToTable("rutas_transporte");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.CodigoRuta)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(r => r.CodigoRuta)
            .IsUnique();

        builder.Property(r => r.NombreComercial)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.TipoServicio)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(r => r.TarifaBase)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(r => r.FrecuenciaMinutos)
            .IsRequired();

        builder.Property(r => r.Activa)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(r => r.TieneIncidente)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(r => r.TipoAlertaActiva)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(r => r.MinutosRetraso)
            .IsRequired()
            .HasDefaultValue(0);

        builder.HasOne<RutaTransporte>()
            .WithMany()
            .HasForeignKey(r => r.RutaAlternativaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}
