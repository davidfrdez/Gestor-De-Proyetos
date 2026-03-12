using DesarrolloColombia.Application.Abstractions.Persistence;
using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using DesarrolloColombia.Domain.Entities;

namespace DesarrolloColombia.Application.Services;

public class ProyectoService : IProyectoService
{
    private readonly IGenericRepository<Proyecto> _proyectoRepository;
    private readonly IGenericRepository<Tarea> _tareaRepository;
    private readonly IGenericRepository<ProyectoResponsable> _proyectoResponsableRepository;
    private readonly IGenericRepository<Responsable> _responsableRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProyectoService(
        IGenericRepository<Proyecto> proyectoRepository,
        IGenericRepository<Tarea> tareaRepository,
        IGenericRepository<ProyectoResponsable> proyectoResponsableRepository,
        IGenericRepository<Responsable> responsableRepository,
        IUnitOfWork unitOfWork)
    {
        _proyectoRepository = proyectoRepository;
        _tareaRepository = tareaRepository;
        _proyectoResponsableRepository = proyectoResponsableRepository;
        _responsableRepository = responsableRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProyectoDto>> ObtenerAsync(string? termino = null, CancellationToken cancellationToken = default)
    {
        var filtro = termino?.Trim();
        var proyectos = await _proyectoRepository.ListAsync(
            p => string.IsNullOrWhiteSpace(filtro)
                 || p.Nombre.Contains(filtro)
                 || p.Codigo.Contains(filtro),
            q => q.OrderByDescending(p => p.CreadoEnUtc),
            cancellationToken);

        if (proyectos.Count == 0)
        {
            return [];
        }

        var proyectoIds = proyectos.Select(p => p.Id).ToArray();
        var tareas = await _tareaRepository.ListAsync(t => proyectoIds.Contains(t.ProyectoId), cancellationToken: cancellationToken);
        var asignaciones = await _proyectoResponsableRepository.ListAsync(a => proyectoIds.Contains(a.ProyectoId), cancellationToken: cancellationToken);

        var tareasPorProyecto = tareas
            .GroupBy(t => t.ProyectoId)
            .ToDictionary(g => g.Key, g => g.Count());

        var responsablesPorProyecto = asignaciones
            .GroupBy(a => a.ProyectoId)
            .ToDictionary(g => g.Key, g => g.Count());

        return proyectos
            .Select(p => new ProyectoDto(
                p.Id,
                p.Codigo,
                p.Nombre,
                p.Descripcion,
                p.Estado,
                p.FechaInicioUtc,
                p.FechaFinUtc,
                tareasPorProyecto.GetValueOrDefault(p.Id),
                responsablesPorProyecto.GetValueOrDefault(p.Id)))
            .ToArray();
    }

    public async Task<ProyectoDetalleDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proyecto = await _proyectoRepository.GetByIdAsync(id, cancellationToken);
        if (proyecto is null)
        {
            return null;
        }

        var tareas = await _tareaRepository.ListAsync(
            t => t.ProyectoId == id,
            q => q.OrderByDescending(t => t.FechaCreacionUtc),
            cancellationToken);

        var asignaciones = await _proyectoResponsableRepository.ListAsync(
            a => a.ProyectoId == id,
            q => q.OrderBy(a => a.FechaAsignacionUtc),
            cancellationToken);

        var responsableIds = asignaciones.Select(a => a.ResponsableId).Distinct().ToArray();
        var responsables = responsableIds.Length == 0
            ? []
            : await _responsableRepository.ListAsync(r => responsableIds.Contains(r.Id), cancellationToken: cancellationToken);

        var responsablesMap = responsables.ToDictionary(r => r.Id, r => r);

        var responsablesDto = asignaciones
            .Where(a => responsablesMap.ContainsKey(a.ResponsableId))
            .Select(a =>
            {
                var responsable = responsablesMap[a.ResponsableId];
                return new ProyectoResponsableDto(
                    responsable.Id,
                    responsable.NombreCompleto,
                    responsable.CorreoElectronico,
                    a.Rol);
            })
            .ToArray();

        var tareasDto = tareas
            .Select(t => new TareaResumenDto(
                t.Id,
                t.Titulo,
                t.Estado,
                t.Prioridad,
                t.ResponsableId))
            .ToArray();

        return new ProyectoDetalleDto(
            proyecto.Id,
            proyecto.Codigo,
            proyecto.Nombre,
            proyecto.Descripcion,
            proyecto.Estado,
            proyecto.FechaInicioUtc,
            proyecto.FechaFinUtc,
            proyecto.CreadoEnUtc,
            proyecto.ActualizadoEnUtc,
            responsablesDto,
            tareasDto);
    }

    public async Task<ProyectoDto> CrearAsync(CreateProyectoRequest request, CancellationToken cancellationToken = default)
    {
        var fechaInicio = request.FechaInicioUtc ?? DateTime.UtcNow;
        if (request.FechaFinUtc.HasValue && request.FechaFinUtc.Value < fechaInicio)
        {
            throw new ArgumentException("La fecha de fin no puede ser menor a la fecha de inicio.");
        }

        var proyecto = new Proyecto
        {
            Id = Guid.NewGuid(),
            Codigo = GenerarCodigoProyecto(),
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion?.Trim(),
            FechaInicioUtc = fechaInicio,
            FechaFinUtc = request.FechaFinUtc,
            CreadoEnUtc = DateTime.UtcNow
        };

        await _proyectoRepository.AddAsync(proyecto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProyectoDto(
            proyecto.Id,
            proyecto.Codigo,
            proyecto.Nombre,
            proyecto.Descripcion,
            proyecto.Estado,
            proyecto.FechaInicioUtc,
            proyecto.FechaFinUtc,
            0,
            0);
    }

    public async Task<ProyectoDto?> ActualizarAsync(Guid id, UpdateProyectoRequest request, CancellationToken cancellationToken = default)
    {
        var proyecto = await _proyectoRepository.GetByIdAsync(id, cancellationToken);
        if (proyecto is null)
        {
            return null;
        }

        if (request.FechaFinUtc.HasValue && request.FechaFinUtc.Value < request.FechaInicioUtc)
        {
            throw new ArgumentException("La fecha de fin no puede ser menor a la fecha de inicio.");
        }

        proyecto.Nombre = request.Nombre.Trim();
        proyecto.Descripcion = request.Descripcion?.Trim();
        proyecto.Estado = request.Estado;
        proyecto.FechaInicioUtc = request.FechaInicioUtc;
        proyecto.FechaFinUtc = request.FechaFinUtc;
        proyecto.ActualizadoEnUtc = DateTime.UtcNow;

        _proyectoRepository.Update(proyecto);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var totalTareas = await _tareaRepository.CountAsync(t => t.ProyectoId == proyecto.Id, cancellationToken);
        var totalResponsables = await _proyectoResponsableRepository.CountAsync(a => a.ProyectoId == proyecto.Id, cancellationToken);

        return new ProyectoDto(
            proyecto.Id,
            proyecto.Codigo,
            proyecto.Nombre,
            proyecto.Descripcion,
            proyecto.Estado,
            proyecto.FechaInicioUtc,
            proyecto.FechaFinUtc,
            totalTareas,
            totalResponsables);
    }

    public async Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proyecto = await _proyectoRepository.GetByIdAsync(id, cancellationToken);
        if (proyecto is null)
        {
            return false;
        }

        _proyectoRepository.Delete(proyecto);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string GenerarCodigoProyecto()
    {
        var token = Guid.NewGuid().ToString("N")[..5].ToUpperInvariant();
        return $"DC-{DateTime.UtcNow:yyyyMMdd}-{token}";
    }
}
