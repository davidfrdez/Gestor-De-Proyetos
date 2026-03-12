using System.ComponentModel.DataAnnotations;

namespace DesarrolloColombia.Application.Dtos;

public sealed class CreateResponsableRequest
{
    [Required]
    [MaxLength(120)]
    public string NombreCompleto { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(160)]
    public string CorreoElectronico { get; init; } = string.Empty;

    public bool Activo { get; init; } = true;
}

public sealed class UpdateResponsableRequest
{
    [Required]
    [MaxLength(120)]
    public string NombreCompleto { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(160)]
    public string CorreoElectronico { get; init; } = string.Empty;

    public bool Activo { get; init; }
}

public sealed record ResponsableDto(
    Guid Id,
    string NombreCompleto,
    string CorreoElectronico,
    bool Activo,
    int TotalTareasAsignadas,
    int TotalProyectosAsignados,
    DateTime CreadoEnUtc);
