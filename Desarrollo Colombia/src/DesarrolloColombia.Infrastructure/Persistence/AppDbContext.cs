using DesarrolloColombia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesarrolloColombia.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<Tarea> Tareas => Set<Tarea>();
    public DbSet<Responsable> Responsables => Set<Responsable>();
    public DbSet<ProyectoResponsable> ProyectoResponsables => Set<ProyectoResponsable>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
