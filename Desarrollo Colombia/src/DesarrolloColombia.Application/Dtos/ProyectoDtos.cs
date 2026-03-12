using System.ComponentModel.DataAnnotations;
using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Application.Dtos;

public sealed class CreateProyectoRequest
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; init; } = string.Empty;

    [MaxLength(800)]
    public string? Descripcion { get; init; }

    public DateTime? FechaInicioUtc { get; init; }
    public DateTime? FechaFinUtc { get; init; }
}

public sealed class UpdateProyectoRequest
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; init; } = string.Empty;

    [MaxLength(800)]
    public string? Descripcion { get; init; }

    public EstadoProyecto Estado { get; init; } = EstadoProyecto.Planificado;
    public DateTime FechaInicioUtc { get; init; }
    public DateTime? FechaFinUtc { get; init; }
}

public sealed record ProyectoResponsableDto(
    Guid ResponsableId,
    string NombreCompleto,
    string CorreoElectronico,
    string Rol);

public sealed record ProyectoDto(
    Guid Id,
    string Codigo,
    string Nombre,
    string? Descripcion,
    EstadoProyecto Estado,
    DateTime FechaInicioUtc,
    DateTime? FechaFinUtc,
    int TotalTareas,
    int TotalResponsables);

public sealed record TareaResumenDto(
    Guid Id,
    string Titulo,
    EstadoTarea Estado,
    PrioridadTarea Prioridad,
    Guid? ResponsableId);

public sealed record ProyectoDetalleDto(
    Guid Id,
    string Codigo,
    string Nombre,
    string? Descripcion,
    EstadoProyecto Estado,
    DateTime FechaInicioUtc,
    DateTime? FechaFinUtc,
    DateTime CreadoEnUtc,
    DateTime? ActualizadoEnUtc,
    IReadOnlyList<ProyectoResponsableDto> Responsables,
    IReadOnlyList<TareaResumenDto> Tareas);
