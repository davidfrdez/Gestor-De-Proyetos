using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Application.Dtos;

public sealed record DashboardEstadoTareaDto(
    EstadoTarea Estado,
    int Total);

public sealed record DashboardCargaResponsableDto(
    Guid ResponsableId,
    string NombreCompleto,
    int TotalTareasAbiertas);

public sealed record DashboardResumenDto(
    int TotalProyectos,
    int ProyectosActivos,
    int TotalTareas,
    int TareasAbiertas,
    int TareasVencidas,
    IReadOnlyList<DashboardEstadoTareaDto> Kanban,
    IReadOnlyList<DashboardCargaResponsableDto> CargaResponsables,
    DateTime GeneradoEnUtc);
