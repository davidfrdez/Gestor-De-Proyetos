using DesarrolloColombia.Application.Dtos;

namespace DesarrolloColombia.Application.Abstractions.Services;

public interface IProyectoService
{
    Task<IReadOnlyList<ProyectoDto>> ObtenerAsync(string? termino = null, CancellationToken cancellationToken = default);
    Task<ProyectoDetalleDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProyectoDto> CrearAsync(CreateProyectoRequest request, CancellationToken cancellationToken = default);
    Task<ProyectoDto?> ActualizarAsync(Guid id, UpdateProyectoRequest request, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default);
}
