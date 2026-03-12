using DesarrolloColombia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesarrolloColombia.Infrastructure.Persistence.Configurations;

public class ProyectoConfiguration : IEntityTypeConfiguration<Proyecto>
{
    public void Configure(EntityTypeBuilder<Proyecto> builder)
    {
        builder.ToTable("Proyectos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(p => p.Codigo)
            .IsUnique();

        builder.Property(p => p.Nombre)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(p => p.Descripcion)
            .HasMaxLength(800);

        builder.Property(p => p.Estado)
            .HasConversion<string>()
            .HasMaxLength(24)
            .IsRequired();

        builder.Property(p => p.FechaInicioUtc)
            .IsRequired();

        builder.Property(p => p.CreadoEnUtc)
            .IsRequired();

        builder.HasMany(p => p.Tareas)
            .WithOne(t => t.Proyecto)
            .HasForeignKey(t => t.ProyectoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.ProyectoResponsables)
            .WithOne(pr => pr.Proyecto)
            .HasForeignKey(pr => pr.ProyectoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
