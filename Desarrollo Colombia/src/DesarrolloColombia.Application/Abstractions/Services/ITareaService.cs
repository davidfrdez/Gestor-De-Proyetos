using DesarrolloColombia.Application.Dtos;
using DesarrolloColombia.Domain.Enums;

namespace DesarrolloColombia.Application.Abstractions.Services;

public interface ITareaService
{
    Task<IReadOnlyList<TareaDto>> ObtenerAsync(
        Guid? proyectoId = null,
        Guid? responsableId = null,
        EstadoTarea? estado = null,
        string? termino = null,
        CancellationToken cancellationToken = default);
    Task<TareaDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TareaDto> CrearAsync(CreateTareaRequest request, CancellationToken cancellationToken = default);
    Task<TareaDto?> ActualizarAsync(Guid id, UpdateTareaRequest request, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default);
}
