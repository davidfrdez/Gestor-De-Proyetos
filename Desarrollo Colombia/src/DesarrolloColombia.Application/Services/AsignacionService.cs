using DesarrolloColombia.Application.Abstractions.Persistence;
using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Domain.Entities;

namespace DesarrolloColombia.Application.Services;

public class AsignacionService : IAsignacionService
{
    private readonly IGenericRepository<Proyecto> _proyectoRepository;
    private readonly IGenericRepository<Responsable> _responsableRepository;
    private readonly IGenericRepository<Tarea> _tareaRepository;
    private readonly IGenericRepository<ProyectoResponsable> _proyectoResponsableRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AsignacionService(
        IGenericRepository<Proyecto> proyectoRepository,
        IGenericRepository<Responsable> responsableRepository,
        IGenericRepository<Tarea> tareaRepository,
        IGenericRepository<ProyectoResponsable> proyectoResponsableRepository,
        IUnitOfWork unitOfWork)
    {
        _proyectoRepository = proyectoRepository;
        _responsableRepository = responsableRepository;
        _tareaRepository = tareaRepository;
        _proyectoResponsableRepository = proyectoResponsableRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> AsignarResponsableAProyectoAsync(
        Guid proyectoId,
        Guid responsableId,
        string? rol = null,
        CancellationToken cancellationToken = default)
    {
        var proyectoExiste = await _proyectoRepository.ExistsAsync(p => p.Id == proyectoId, cancellationToken);
        var responsableExiste = await _responsableRepository.ExistsAsync(r => r.Id == responsableId, cancellationToken);
        if (!proyectoExiste || !responsableExiste)
        {
            return false;
        }

        var asignacion = await _proyectoResponsableRepository.FirstOrDefaultAsync(
            a => a.ProyectoId == proyectoId && a.ResponsableId == responsableId,
            cancellationToken);

        if (asignacion is null)
        {
            await _proyectoResponsableRepository.AddAsync(new ProyectoResponsable
            {
                ProyectoId = proyectoId,
                ResponsableId = responsableId,
                Rol = string.IsNullOrWhiteSpace(rol) ? "Miembro" : rol.Trim(),
                FechaAsignacionUtc = DateTime.UtcNow
            }, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(rol) && !string.Equals(asignacion.Rol, rol.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            asignacion.Rol = rol.Trim();
            _proyectoResponsableRepository.Update(asignacion);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoverResponsableDeProyectoAsync(Guid proyectoId, Guid responsableId, CancellationToken cancellationToken = default)
    {
        var asignacion = await _proyectoResponsableRepository.FirstOrDefaultAsync(
            a => a.ProyectoId == proyectoId && a.ResponsableId == responsableId,
            cancellationToken);

        if (asignacion is null)
        {
            return false;
        }

        var tareasAsignadas = await _tareaRepository.ListAsync(
            t => t.ProyectoId == proyectoId && t.ResponsableId == responsableId,
            cancellationToken: cancellationToken);

        foreach (var tarea in tareasAsignadas)
        {
            tarea.ResponsableId = null;
            tarea.FechaActualizacionUtc = DateTime.UtcNow;
            _tareaRepository.Update(tarea);
        }

        _proyectoResponsableRepository.Delete(asignacion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> AsignarResponsableATareaAsync(Guid tareaId, Guid responsableId, CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdAsync(tareaId, cancellationToken);
        var responsable = await _responsableRepository.GetByIdAsync(responsableId, cancellationToken);

        if (tarea is null || responsable is null)
        {
            return false;
        }

        if (!responsable.Activo)
        {
            throw new ArgumentException("No se puede asignar una tarea a un responsable inactivo.");
        }

        var asignadoAlProyecto = await _proyectoResponsableRepository.ExistsAsync(
            a => a.ProyectoId == tarea.ProyectoId && a.ResponsableId == responsableId,
            cancellationToken);

        if (!asignadoAlProyecto)
        {
            await _proyectoResponsableRepository.AddAsync(new ProyectoResponsable
            {
                ProyectoId = tarea.ProyectoId,
                ResponsableId = responsableId,
                Rol = "Colaborador"
            }, cancellationToken);
        }

        tarea.ResponsableId = responsableId;
        tarea.FechaActualizacionUtc = DateTime.UtcNow;

        _tareaRepository.Update(tarea);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DesasignarResponsableDeTareaAsync(Guid tareaId, CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdAsync(tareaId, cancellationToken);
        if (tarea is null)
        {
            return false;
        }

        tarea.ResponsableId = null;
        tarea.FechaActualizacionUtc = DateTime.UtcNow;
        _tareaRepository.Update(tarea);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
