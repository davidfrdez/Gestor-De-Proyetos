using System.ComponentModel.DataAnnotations;
using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Application.Dtos;

public sealed class CreateTareaRequest
{
    [Required]
    public Guid ProyectoId { get; init; }

    public Guid? ResponsableId { get; init; }

    [Required]
    [MaxLength(140)]
    public string Titulo { get; init; } = string.Empty;

    [MaxLength(1200)]
    public string? Descripcion { get; init; }

    public EstadoTarea Estado { get; init; } = EstadoTarea.PorHacer;
    public PrioridadTarea Prioridad { get; init; } = PrioridadTarea.Media;
    public DateTime? FechaVencimientoUtc { get; init; }
}

public sealed class UpdateTareaRequest
{
    [Required]
    public Guid ProyectoId { get; init; }

    public Guid? ResponsableId { get; init; }

    [Required]
    [MaxLength(140)]
    public string Titulo { get; init; } = string.Empty;

    [MaxLength(1200)]
    public string? Descripcion { get; init; }

    public EstadoTarea Estado { get; init; }
    public PrioridadTarea Prioridad { get; init; }
    public DateTime? FechaVencimientoUtc { get; init; }
}

public sealed record TareaDto(
    Guid Id,
    Guid ProyectoId,
    string ProyectoNombre,
    Guid? ResponsableId,
    string? ResponsableNombre,
    string Titulo,
    string? Descripcion,
    EstadoTarea Estado,
    PrioridadTarea Prioridad,
    DateTime FechaCreacionUtc,
    DateTime? FechaActualizacionUtc,
    DateTime? FechaVencimientoUtc);
