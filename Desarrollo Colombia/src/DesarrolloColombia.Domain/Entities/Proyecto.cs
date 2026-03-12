using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Domain.Entities;

public class Proyecto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public EstadoProyecto Estado { get; set; } = EstadoProyecto.Planificado;
    public DateTime FechaInicioUtc { get; set; } = DateTime.UtcNow;
    public DateTime? FechaFinUtc { get; set; }
    public DateTime CreadoEnUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ActualizadoEnUtc { get; set; }

    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    public ICollection<ProyectoResponsable> ProyectoResponsables { get; set; } = new List<ProyectoResponsable>();
}
