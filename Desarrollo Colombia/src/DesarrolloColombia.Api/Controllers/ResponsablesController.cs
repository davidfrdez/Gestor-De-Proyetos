using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DesarrolloColombia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResponsablesController : ControllerBase
{
    private readonly IResponsableService _responsableService;

    public ResponsablesController(IResponsableService responsableService)
    {
        _responsableService = responsableService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ResponsableDto>>> Obtener([FromQuery] string? termino, CancellationToken cancellationToken)
    {
        var responsables = await _responsableService.ObtenerAsync(termino, cancellationToken);
        return Ok(responsables);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ResponsableDto>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var responsable = await _responsableService.ObtenerPorIdAsync(id, cancellationToken);
        return responsable is null ? NotFound() : Ok(responsable);
    }

    [HttpPost]
    public async Task<ActionResult<ResponsableDto>> Crear([FromBody] CreateResponsableRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var responsable = await _responsableService.CrearAsync(request, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = responsable.Id }, responsable);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ResponsableDto>> Actualizar(Guid id, [FromBody] UpdateResponsableRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var responsable = await _responsableService.ActualizarAsync(id, request, cancellationToken);
            return responsable is null ? NotFound() : Ok(responsable);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken cancellationToken)
    {
        var eliminado = await _responsableService.EliminarAsync(id, cancellationToken);
        return eliminado ? NoContent() : NotFound();
    }
}
