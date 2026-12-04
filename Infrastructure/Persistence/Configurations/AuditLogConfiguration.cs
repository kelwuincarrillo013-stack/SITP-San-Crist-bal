using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");

        builder.HasKey(a => a.Id);

        // Clave de alto rendimiento para una tabla append-only.
        builder.Property(a => a.Id)
            .UseIdentityAlwaysColumn();

        builder.Property(a => a.EntityName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.EntityId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.Action)
            .IsRequired()
            .HasMaxLength(20);

        // Delta de cambios en el tipo semi-estructurado nativo JSONB de PostgreSQL 15.
        builder.Property(a => a.ChangesJson)
            .IsRequired()
            .HasColumnType("jsonb");

        // Trazabilidad de red con el tipo nativo inet (soporta IPv4 e IPv6).
        // Npgsql expone inet como System.Net.IPAddress, por eso se declara el conversor.
        builder.Property(a => a.IpAddress)
            .IsRequired()
            .HasColumnType("inet")
            .HasConversion(
                value => System.Net.IPAddress.Parse(value),
                value => value.ToString());

        builder.Property(a => a.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("NOW()");

        builder.HasIndex(a => a.EntityName);
        builder.HasIndex(a => a.CreatedAt);
    }
}
