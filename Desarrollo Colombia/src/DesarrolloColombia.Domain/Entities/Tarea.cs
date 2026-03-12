using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Domain.Entities;

public class Tarea
{
    public Guid Id { get; set; }
    public Guid ProyectoId { get; set; }
    public Guid? ResponsableId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public EstadoTarea Estado { get; set; } = EstadoTarea.PorHacer;
    public PrioridadTarea Prioridad { get; set; } = PrioridadTarea.Media;
    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;
    public DateTime? FechaActualizacionUtc { get; set; }
    public DateTime? FechaVencimientoUtc { get; set; }

    public Proyecto Proyecto { get; set; } = null!;
    public Responsable? Responsable { get; set; }
}
