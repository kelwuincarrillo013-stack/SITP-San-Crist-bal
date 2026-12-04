using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.CodigoUsuario)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(u => u.CodigoUsuario)
            .IsUnique();

        builder.Property(u => u.NombreCompleto)
            .IsRequired()
            .HasMaxLength(150);

        // Rol RBAC persistido como texto legible ("Admin", "Dispatcher", "Driver", "Passenger").
        builder.Property(u => u.Rol)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        // Credenciales: siempre hash + salt, jamás texto plano.
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(u => u.PasswordSalt)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(u => u.CodigoLicencia)
            .HasMaxLength(50);

        builder.Property(u => u.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne<RutaTransporte>()
            .WithMany()
            .HasForeignKey(u => u.RutaAsignadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(u => !u.IsDeleted);
    }
}
