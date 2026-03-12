using DesarrolloColombia.Application.Abstractions.Persistence;
using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using DesarrolloColombia.Domain.Entities;
using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IGenericRepository<Proyecto> _proyectoRepository;
    private readonly IGenericRepository<Tarea> _tareaRepository;
    private readonly IGenericRepository<Responsable> _responsableRepository;

    public DashboardService(
        IGenericRepository<Proyecto> proyectoRepository,
        IGenericRepository<Tarea> tareaRepository,
        IGenericRepository<Responsable> responsableRepository)
    {
        _proyectoRepository = proyectoRepository;
        _tareaRepository = tareaRepository;
        _responsableRepository = responsableRepository;
    }

    public async Task<DashboardResumenDto> ObtenerResumenAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        var totalProyectos = await _proyectoRepository.CountAsync(cancellationToken: cancellationToken);
        var proyectosActivos = await _proyectoRepository.CountAsync(
            p => p.Estado == EstadoProyecto.EnCurso || p.Estado == EstadoProyecto.EnRiesgo,
            cancellationToken);

        var totalTareas = await _tareaRepository.CountAsync(cancellationToken: cancellationToken);
        var tareasAbiertas = await _tareaRepository.CountAsync(
            t => t.Estado != EstadoTarea.Hecha,
            cancellationToken);
        var tareasVencidas = await _tareaRepository.CountAsync(
            t => t.Estado != EstadoTarea.Hecha
                 && t.FechaVencimientoUtc.HasValue
                 && t.FechaVencimientoUtc.Value < utcNow,
            cancellationToken);

        var kanban = new List<DashboardEstadoTareaDto>();
        foreach (var estado in Enum.GetValues<EstadoTarea>())
        {
            var totalPorEstado = await _tareaRepository.CountAsync(t => t.Estado == estado, cancellationToken);
            kanban.Add(new DashboardEstadoTareaDto(estado, totalPorEstado));
        }

        var responsables = await _responsableRepository.ListAsync(
            r => r.Activo,
            q => q.OrderBy(r => r.NombreCompleto),
            cancellationToken);

        var responsablesIds = responsables.Select(r => r.Id).ToArray();
        var tareasAsignadas = responsablesIds.Length == 0
            ? []
            : await _tareaRepository.ListAsync(
                t => t.ResponsableId.HasValue
                     && responsablesIds.Contains(t.ResponsableId.Value)
                     && t.Estado != EstadoTarea.Hecha,
                cancellationToken: cancellationToken);

        var cargaPorResponsable = tareasAsignadas
            .GroupBy(t => t.ResponsableId!.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        var carga = responsables
            .Select(r => new DashboardCargaResponsableDto(
                r.Id,
                r.NombreCompleto,
                cargaPorResponsable.GetValueOrDefault(r.Id)))
            .ToArray();

        return new DashboardResumenDto(
            totalProyectos,
            proyectosActivos,
            totalTareas,
            tareasAbiertas,
            tareasVencidas,
            kanban,
            carga,
            utcNow);
    }
}
