using DesarrolloColombia.Application.Dtos;

namespace DesarrolloColombia.Application.Abstractions.Services;

public interface IDashboardService
{
    Task<DashboardResumenDto> ObtenerResumenAsync(CancellationToken cancellationToken = default);
}
