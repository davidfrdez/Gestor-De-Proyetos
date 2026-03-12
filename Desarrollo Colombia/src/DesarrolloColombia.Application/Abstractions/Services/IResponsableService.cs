using DesarrolloColombia.Application.Dtos;

namespace DesarrolloColombia.Application.Abstractions.Services;

public interface IResponsableService
{
    Task<IReadOnlyList<ResponsableDto>> ObtenerAsync(string? termino = null, CancellationToken cancellationToken = default);
    Task<ResponsableDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ResponsableDto> CrearAsync(CreateResponsableRequest request, CancellationToken cancellationToken = default);
    Task<ResponsableDto?> ActualizarAsync(Guid id, UpdateResponsableRequest request, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default);
}
