namespace DesarrolloColombia.Application.Abstractions.Services;

public interface IAsignacionService
{
    Task<bool> AsignarResponsableAProyectoAsync(Guid proyectoId, Guid responsableId, string? rol = null, CancellationToken cancellationToken = default);
    Task<bool> RemoverResponsableDeProyectoAsync(Guid proyectoId, Guid responsableId, CancellationToken cancellationToken = default);
    Task<bool> AsignarResponsableATareaAsync(Guid tareaId, Guid responsableId, CancellationToken cancellationToken = default);
    Task<bool> DesasignarResponsableDeTareaAsync(Guid tareaId, CancellationToken cancellationToken = default);
}
