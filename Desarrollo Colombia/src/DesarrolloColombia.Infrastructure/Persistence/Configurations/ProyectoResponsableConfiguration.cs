using DesarrolloColombia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesarrolloColombia.Infrastructure.Persistence.Configurations;

public class ProyectoResponsableConfiguration : IEntityTypeConfiguration<ProyectoResponsable>
{
    public void Configure(EntityTypeBuilder<ProyectoResponsable> builder)
    {
        builder.ToTable("ProyectoResponsables");
        builder.HasKey(pr => new { pr.ProyectoId, pr.ResponsableId });

        builder.Property(pr => pr.Rol)
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(pr => pr.FechaAsignacionUtc)
            .IsRequired();

        builder.HasIndex(pr => pr.ResponsableId);
    }
}
