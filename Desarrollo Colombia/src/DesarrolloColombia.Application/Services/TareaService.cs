using DesarrolloColombia.Application.Abstractions.Persistence;
using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using DesarrolloColombia.Domain.Entities;
using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Application.Services;

public class TareaService : ITareaService
{
    private readonly IGenericRepository<Tarea> _tareaRepository;
    private readonly IGenericRepository<Proyecto> _proyectoRepository;
    private readonly IGenericRepository<Responsable> _responsableRepository;
    private readonly IGenericRepository<ProyectoResponsable> _proyectoResponsableRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TareaService(
        IGenericRepository<Tarea> tareaRepository,
        IGenericRepository<Proyecto> proyectoRepository,
        IGenericRepository<Responsable> responsableRepository,
        IGenericRepository<ProyectoResponsable> proyectoResponsableRepository,
        IUnitOfWork unitOfWork)
    {
        _tareaRepository = tareaRepository;
        _proyectoRepository = proyectoRepository;
        _responsableRepository = responsableRepository;
        _proyectoResponsableRepository = proyectoResponsableRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TareaDto>> ObtenerAsync(
        Guid? proyectoId = null,
        Guid? responsableId = null,
        EstadoTarea? estado = null,
        string? termino = null,
        CancellationToken cancellationToken = default)
    {
        var filtro = termino?.Trim();

        var tareas = await _tareaRepository.ListAsync(
            t => (!proyectoId.HasValue || t.ProyectoId == proyectoId.Value)
                 && (!responsableId.HasValue || t.ResponsableId == responsableId.Value)
                 && (!estado.HasValue || t.Estado == estado.Value)
                 && (string.IsNullOrWhiteSpace(filtro)
                     || t.Titulo.Contains(filtro)
                     || (t.Descripcion != null && t.Descripcion.Contains(filtro))),
            q => q.OrderByDescending(t => t.FechaCreacionUtc),
            cancellationToken);

        if (tareas.Count == 0)
        {
            return [];
        }

        var proyectoIds = tareas.Select(t => t.ProyectoId).Distinct().ToArray();
        var responsableIds = tareas.Where(t => t.ResponsableId.HasValue).Select(t => t.ResponsableId!.Value).Distinct().ToArray();

        var proyectos = await _proyectoRepository.ListAsync(p => proyectoIds.Contains(p.Id), cancellationToken: cancellationToken);
        var responsables = responsableIds.Length == 0
            ? []
            : await _responsableRepository.ListAsync(r => responsableIds.Contains(r.Id), cancellationToken: cancellationToken);

        var proyectosMap = proyectos.ToDictionary(p => p.Id, p => p.Nombre);
        var responsablesMap = responsables.ToDictionary(r => r.Id, r => r.NombreCompleto);

        return tareas
            .Select(t => MapTarea(t, proyectosMap, responsablesMap))
            .ToArray();
    }

    public async Task<TareaDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdAsync(id, cancellationToken);
        if (tarea is null)
        {
            return null;
        }

        var proyecto = await _proyectoRepository.GetByIdAsync(tarea.ProyectoId, cancellationToken);
        var responsable = tarea.ResponsableId.HasValue
            ? await _responsableRepository.GetByIdAsync(tarea.ResponsableId.Value, cancellationToken)
            : null;

        var proyectosMap = new Dictionary<Guid, string>
        {
            [tarea.ProyectoId] = proyecto?.Nombre ?? "Proyecto no disponible"
        };

        var responsablesMap = responsable is null
            ? new Dictionary<Guid, string>()
            : new Dictionary<Guid, string> { [responsable.Id] = responsable.NombreCompleto };

        return MapTarea(tarea, proyectosMap, responsablesMap);
    }

    public async Task<TareaDto> CrearAsync(CreateTareaRequest request, CancellationToken cancellationToken = default)
    {
        var proyecto = await _proyectoRepository.GetByIdAsync(request.ProyectoId, cancellationToken);
        if (proyecto is null)
        {
            throw new ArgumentException("El proyecto indicado no existe.");
        }

        Responsable? responsable = null;
        if (request.ResponsableId.HasValue)
        {
            responsable = await _responsableRepository.GetByIdAsync(request.ResponsableId.Value, cancellationToken);
            if (responsable is null)
            {
                throw new ArgumentException("El responsable indicado no existe.");
            }

            if (!responsable.Activo)
            {
                throw new ArgumentException("No se puede asignar una tarea a un responsable inactivo.");
            }

            var estaAsignadoAlProyecto = await _proyectoResponsableRepository.ExistsAsync(
                a => a.ProyectoId == request.ProyectoId && a.ResponsableId == request.ResponsableId.Value,
                cancellationToken);

            if (!estaAsignadoAlProyecto)
            {
                await _proyectoResponsableRepository.AddAsync(new ProyectoResponsable
                {
                    ProyectoId = request.ProyectoId,
                    ResponsableId = request.ResponsableId.Value,
                    Rol = "Colaborador"
                }, cancellationToken);
            }
        }

        var tarea = new Tarea
        {
            Id = Guid.NewGuid(),
            ProyectoId = request.ProyectoId,
            ResponsableId = request.ResponsableId,
            Titulo = request.Titulo.Trim(),
            Descripcion = request.Descripcion?.Trim(),
            Estado = request.Estado,
            Prioridad = request.Prioridad,
            FechaVencimientoUtc = request.FechaVencimientoUtc,
            FechaCreacionUtc = DateTime.UtcNow
        };

        await _tareaRepository.AddAsync(tarea, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TareaDto(
            tarea.Id,
            tarea.ProyectoId,
            proyecto.Nombre,
            tarea.ResponsableId,
            responsable?.NombreCompleto,
            tarea.Titulo,
            tarea.Descripcion,
            tarea.Estado,
            tarea.Prioridad,
            tarea.FechaCreacionUtc,
            tarea.FechaActualizacionUtc,
            tarea.FechaVencimientoUtc);
    }

    public async Task<TareaDto?> ActualizarAsync(Guid id, UpdateTareaRequest request, CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdAsync(id, cancellationToken);
        if (tarea is null)
        {
            return null;
        }

        var proyecto = await _proyectoRepository.GetByIdAsync(request.ProyectoId, cancellationToken);
        if (proyecto is null)
        {
            throw new ArgumentException("El proyecto indicado no existe.");
        }

        Responsable? responsable = null;
        if (request.ResponsableId.HasValue)
        {
            responsable = await _responsableRepository.GetByIdAsync(request.ResponsableId.Value, cancellationToken);
            if (responsable is null)
            {
                throw new ArgumentException("El responsable indicado no existe.");
            }

            if (!responsable.Activo)
            {
                throw new ArgumentException("No se puede asignar una tarea a un responsable inactivo.");
            }

            var estaAsignadoAlProyecto = await _proyectoResponsableRepository.ExistsAsync(
                a => a.ProyectoId == request.ProyectoId && a.ResponsableId == request.ResponsableId.Value,
                cancellationToken);

            if (!estaAsignadoAlProyecto)
            {
                await _proyectoResponsableRepository.AddAsync(new ProyectoResponsable
                {
                    ProyectoId = request.ProyectoId,
                    ResponsableId = request.ResponsableId.Value,
                    Rol = "Colaborador"
                }, cancellationToken);
            }
        }

        tarea.ProyectoId = request.ProyectoId;
        tarea.ResponsableId = request.ResponsableId;
        tarea.Titulo = request.Titulo.Trim();
        tarea.Descripcion = request.Descripcion?.Trim();
        tarea.Estado = request.Estado;
        tarea.Prioridad = request.Prioridad;
        tarea.FechaVencimientoUtc = request.FechaVencimientoUtc;
        tarea.FechaActualizacionUtc = DateTime.UtcNow;

        _tareaRepository.Update(tarea);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TareaDto(
            tarea.Id,
            tarea.ProyectoId,
            proyecto.Nombre,
            tarea.ResponsableId,
            responsable?.NombreCompleto,
            tarea.Titulo,
            tarea.Descripcion,
            tarea.Estado,
            tarea.Prioridad,
            tarea.FechaCreacionUtc,
            tarea.FechaActualizacionUtc,
            tarea.FechaVencimientoUtc);
    }

    public async Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdAsync(id, cancellationToken);
        if (tarea is null)
        {
            return false;
        }

        _tareaRepository.Delete(tarea);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static TareaDto MapTarea(
        Tarea tarea,
        IReadOnlyDictionary<Guid, string> proyectos,
        IReadOnlyDictionary<Guid, string> responsables)
    {
        var proyectoNombre = proyectos.GetValueOrDefault(tarea.ProyectoId, "Proyecto no disponible");
        var responsableNombre = tarea.ResponsableId.HasValue
            ? responsables.GetValueOrDefault(tarea.ResponsableId.Value)
            : null;

        return new TareaDto(
            tarea.Id,
            tarea.ProyectoId,
            proyectoNombre,
            tarea.ResponsableId,
            responsableNombre,
            tarea.Titulo,
            tarea.Descripcion,
            tarea.Estado,
            tarea.Prioridad,
            tarea.FechaCreacionUtc,
            tarea.FechaActualizacionUtc,
            tarea.FechaVencimientoUtc);
    }
}
