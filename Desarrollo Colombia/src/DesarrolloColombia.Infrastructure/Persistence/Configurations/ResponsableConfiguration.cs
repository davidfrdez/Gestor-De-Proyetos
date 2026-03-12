using DesarrolloColombia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesarrolloColombia.Infrastructure.Persistence.Configurations;

public class ResponsableConfiguration : IEntityTypeConfiguration<Responsable>
{
    public void Configure(EntityTypeBuilder<Responsable> builder)
    {
        builder.ToTable("Responsables");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.NombreCompleto)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(r => r.CorreoElectronico)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(r => r.CreadoEnUtc)
            .IsRequired();

        builder.HasIndex(r => r.CorreoElectronico)
            .IsUnique();

        builder.HasMany(r => r.ProyectoResponsables)
            .WithOne(pr => pr.Responsable)
            .HasForeignKey(pr => pr.ResponsableId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
