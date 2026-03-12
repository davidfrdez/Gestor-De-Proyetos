using DesarrolloColombia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DesarrolloColombia.Infrastructure.Persistence.Configurations;

public class TareaConfiguration : IEntityTypeConfiguration<Tarea>
{
    public void Configure(EntityTypeBuilder<Tarea> builder)
    {
        builder.ToTable("Tareas");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Titulo)
            .HasMaxLength(140)
            .IsRequired();

        builder.Property(t => t.Descripcion)
            .HasMaxLength(1200);

        builder.Property(t => t.Estado)
            .HasConversion<string>()
            .HasMaxLength(24)
            .IsRequired();

        builder.Property(t => t.Prioridad)
            .HasConversion<string>()
            .HasMaxLength(24)
            .IsRequired();

        builder.Property(t => t.FechaCreacionUtc)
            .IsRequired();

        builder.HasIndex(t => new { t.ProyectoId, t.Estado });
        builder.HasIndex(t => t.ResponsableId);

        builder.HasOne(t => t.Responsable)
            .WithMany(r => r.TareasAsignadas)
            .HasForeignKey(t => t.ResponsableId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
