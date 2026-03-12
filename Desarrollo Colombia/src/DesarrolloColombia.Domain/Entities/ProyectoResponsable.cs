namespace DesarrolloColombia.Domain.Entities;

public class ProyectoResponsable
{
    public Guid ProyectoId { get; set; }
    public Guid ResponsableId { get; set; }
    public string Rol { get; set; } = "Miembro";
    public DateTime FechaAsignacionUtc { get; set; } = DateTime.UtcNow;

    public Proyecto Proyecto { get; set; } = null!;
    public Responsable Responsable { get; set; } = null!;
}
