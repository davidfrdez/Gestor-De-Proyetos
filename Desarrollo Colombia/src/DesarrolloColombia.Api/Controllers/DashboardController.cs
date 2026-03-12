using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DesarrolloColombia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("resumen")]
    public async Task<ActionResult<DashboardResumenDto>> ObtenerResumen(CancellationToken cancellationToken)
    {
        var resumen = await _dashboardService.ObtenerResumenAsync(cancellationToken);
        return Ok(resumen);
    }
}
