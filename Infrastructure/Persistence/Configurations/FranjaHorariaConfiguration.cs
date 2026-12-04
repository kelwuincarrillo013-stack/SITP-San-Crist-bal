using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class FranjaHorariaConfiguration : IEntityTypeConfiguration<FranjaHoraria>
{
    public void Configure(EntityTypeBuilder<FranjaHoraria> builder)
    {
        builder.ToTable("franjas_horarias");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.CodigoFranja)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(f => f.CodigoFranja)
            .IsUnique();

        builder.Property(f => f.HoraInicio)
            .IsRequired()
            .HasColumnType("time");

        builder.Property(f => f.HoraFin)
            .IsRequired()
            .HasColumnType("time");

        builder.Property(f => f.FactorMultiplicadorTrafico)
            .IsRequired()
            .HasPrecision(4, 2);

        builder.HasQueryFilter(f => !f.IsDeleted);
    }
}
