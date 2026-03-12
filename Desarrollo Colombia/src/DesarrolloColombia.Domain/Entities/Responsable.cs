namespace DesarrolloColombia.Domain.Entities;

public class Responsable
{
    public Guid Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime CreadoEnUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Tarea> TareasAsignadas { get; set; } = new List<Tarea>();
    public ICollection<ProyectoResponsable> ProyectoResponsables { get; set; } = new List<ProyectoResponsable>();
}
