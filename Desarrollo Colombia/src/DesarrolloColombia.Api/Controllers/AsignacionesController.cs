using DesarrolloColombia.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace DesarrolloColombia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsignacionesController : ControllerBase
{
    private readonly IAsignacionService _asignacionService;

    public AsignacionesController(IAsignacionService asignacionService)
    {
        _asignacionService = asignacionService;
    }

    [HttpPost("proyectos/{proyectoId:guid}/responsables/{responsableId:guid}")]
    public async Task<IActionResult> AsignarResponsableAProyecto(
        Guid proyectoId,
        Guid responsableId,
        [FromBody] AsignarRolRequest? request,
        CancellationToken cancellationToken)
    {
        var resultado = await _asignacionService.AsignarResponsableAProyectoAsync(
            proyectoId,
            responsableId,
            request?.Rol,
            cancellationToken);

        return resultado ? NoContent() : NotFound();
    }

    [HttpDelete("proyectos/{proyectoId:guid}/responsables/{responsableId:guid}")]
    public async Task<IActionResult> RemoverResponsableDeProyecto(Guid proyectoId, Guid responsableId, CancellationToken cancellationToken)
    {
        var resultado = await _asignacionService.RemoverResponsableDeProyectoAsync(proyectoId, responsableId, cancellationToken);
        return resultado ? NoContent() : NotFound();
    }

    [HttpPost("tareas/{tareaId:guid}/responsables/{responsableId:guid}")]
    public async Task<IActionResult> AsignarResponsableATarea(Guid tareaId, Guid responsableId, CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _asignacionService.AsignarResponsableATareaAsync(tareaId, responsableId, cancellationToken);
            return resultado ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("tareas/{tareaId:guid}/responsables")]
    public async Task<IActionResult> DesasignarResponsableDeTarea(Guid tareaId, CancellationToken cancellationToken)
    {
        var resultado = await _asignacionService.DesasignarResponsableDeTareaAsync(tareaId, cancellationToken);
        return resultado ? NoContent() : NotFound();
    }
}

public sealed class AsignarRolRequest
{
    public string? Rol { get; init; }
}
