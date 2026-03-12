using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DesarrolloColombia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProyectosController : ControllerBase
{
    private readonly IProyectoService _proyectoService;

    public ProyectosController(IProyectoService proyectoService)
    {
        _proyectoService = proyectoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProyectoDto>>> Obtener([FromQuery] string? termino, CancellationToken cancellationToken)
    {
        var proyectos = await _proyectoService.ObtenerAsync(termino, cancellationToken);
        return Ok(proyectos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProyectoDetalleDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var proyecto = await _proyectoService.ObtenerPorIdAsync(id, cancellationToken);
        return proyecto is null ? NotFound() : Ok(proyecto);
    }

    [HttpPost]
    public async Task<ActionResult<ProyectoDto>> Crear([FromBody] CreateProyectoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var proyecto = await _proyectoService.CrearAsync(request, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = proyecto.Id }, proyecto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProyectoDto>> Actualizar(Guid id, [FromBody] UpdateProyectoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var proyecto = await _proyectoService.ActualizarAsync(id, request, cancellationToken);
            return proyecto is null ? NotFound() : Ok(proyecto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        var eliminado = await _proyectoService.EliminarAsync(id, cancellationToken);
        return eliminado ? NoContent() : NotFound();
    }
}
