using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using DesarrolloColombia.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DesarrolloColombia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly ITareaService _tareaService;

    public TareasController(ITareaService tareaService)
    {
        _tareaService = tareaService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TareaDto>>> Obtener(
        [FromQuery] Guid? proyectoId,
        [FromQuery] Guid? responsableId,
        [FromQuery] EstadoTarea? estado,
        [FromQuery] string? termino,
        CancellationToken cancellationToken)
    {
        var tareas = await _tareaService.ObtenerAsync(proyectoId, responsableId, estado, termino, cancellationToken);
        return Ok(tareas);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TareaDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var tarea = await _tareaService.ObtenerPorIdAsync(id, cancellationToken);
        return tarea is null ? NotFound() : Ok(tarea);
    }

    [HttpPost]
    public async Task<ActionResult<TareaDto>> Crear([FromBody] CreateTareaRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var tarea = await _tareaService.CrearAsync(request, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = tarea.Id }, tarea);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TareaDto>> Actualizar(Guid id, [FromBody] UpdateTareaRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var tarea = await _tareaService.ActualizarAsync(id, request, cancellationToken);
            return tarea is null ? NotFound() : Ok(tarea);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        var eliminado = await _tareaService.EliminarAsync(id, cancellationToken);
        return eliminado ? NoContent() : NotFound();
    }
}
