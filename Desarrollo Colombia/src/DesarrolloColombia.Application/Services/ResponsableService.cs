using DesarrolloColombia.Application.Abstractions.Persistence;
using DesarrolloColombia.Application.Abstractions.Services;
using DesarrolloColombia.Application.Dtos;
using DesarrolloColombia.Domain.Entities;

namespace DesarrolloColombia.Application.Services;

public class ResponsableService : IResponsableService
{
    private readonly IGenericRepository<Responsable> _responsableRepository;
    private readonly IGenericRepository<Tarea> _tareaRepository;
    private readonly IGenericRepository<ProyectoResponsable> _proyectoResponsableRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ResponsableService(
        IGenericRepository<Responsable> responsableRepository,
        IGenericRepository<Tarea> tareaRepository,
        IGenericRepository<ProyectoResponsable> proyectoResponsableRepository,
        IUnitOfWork unitOfWork)
    {
        _responsableRepository = responsableRepository;
        _tareaRepository = tareaRepository;
        _proyectoResponsableRepository = proyectoResponsableRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ResponsableDto>> ObtenerAsync(string? termino = null, CancellationToken cancellationToken = default)
    {
        var filtro = termino?.Trim();
        var responsables = await _responsableRepository.ListAsync(
            r => string.IsNullOrWhiteSpace(filtro)
                 || r.NombreCompleto.Contains(filtro)
                 || r.CorreoElectronico.Contains(filtro),
            q => q.OrderBy(r => r.NombreCompleto),
            cancellationToken);

        if (responsables.Count == 0)
        {
            return [];
        }

        var responsableIds = responsables.Select(r => r.Id).ToArray();
        var tareas = await _tareaRepository.ListAsync(t => t.ResponsableId.HasValue && responsableIds.Contains(t.ResponsableId.Value), cancellationToken: cancellationToken);
        var proyectos = await _proyectoResponsableRepository.ListAsync(a => responsableIds.Contains(a.ResponsableId), cancellationToken: cancellationToken);

        var tareasPorResponsable = tareas
            .GroupBy(t => t.ResponsableId!.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        var proyectosPorResponsable = proyectos
            .GroupBy(a => a.ResponsableId)
            .ToDictionary(g => g.Key, g => g.Count());

        return responsables
            .Select(r => new ResponsableDto(
                r.Id,
                r.NombreCompleto,
                r.CorreoElectronico,
                r.Activo,
                tareasPorResponsable.GetValueOrDefault(r.Id),
                proyectosPorResponsable.GetValueOrDefault(r.Id),
                r.CreadoEnUtc))
            .ToArray();
    }

    public async Task<ResponsableDto?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var responsable = await _responsableRepository.GetByIdAsync(id, cancellationToken);
        if (responsable is null)
        {
            return null;
        }

        var totalTareas = await _tareaRepository.CountAsync(t => t.ResponsableId == id, cancellationToken);
        var totalProyectos = await _proyectoResponsableRepository.CountAsync(a => a.ResponsableId == id, cancellationToken);

        return new ResponsableDto(
            responsable.Id,
            responsable.NombreCompleto,
            responsable.CorreoElectronico,
            responsable.Activo,
            totalTareas,
            totalProyectos,
            responsable.CreadoEnUtc);
    }

    public async Task<ResponsableDto> CrearAsync(CreateResponsableRequest request, CancellationToken cancellationToken = default)
    {
        var correo = request.CorreoElectronico.Trim().ToLowerInvariant();
        var existe = await _responsableRepository.ExistsAsync(r => r.CorreoElectronico == correo, cancellationToken);
        if (existe)
        {
            throw new ArgumentException("Ya existe un responsable registrado con este correo.");
        }

        var responsable = new Responsable
        {
            Id = Guid.NewGuid(),
            NombreCompleto = request.NombreCompleto.Trim(),
            CorreoElectronico = correo,
            Activo = request.Activo,
            CreadoEnUtc = DateTime.UtcNow
        };

        await _responsableRepository.AddAsync(responsable, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ResponsableDto(
            responsable.Id,
            responsable.NombreCompleto,
            responsable.CorreoElectronico,
            responsable.Activo,
            0,
            0,
            responsable.CreadoEnUtc);
    }

    public async Task<ResponsableDto?> ActualizarAsync(Guid id, UpdateResponsableRequest request, CancellationToken cancellationToken = default)
    {
        var responsable = await _responsableRepository.GetByIdAsync(id, cancellationToken);
        if (responsable is null)
        {
            return null;
        }

        var correo = request.CorreoElectronico.Trim().ToLowerInvariant();
        var correoEnUso = await _responsableRepository.ExistsAsync(
            r => r.CorreoElectronico == correo && r.Id != id,
            cancellationToken);

        if (correoEnUso)
        {
            throw new ArgumentException("Ya existe un responsable registrado con este correo.");
        }

        responsable.NombreCompleto = request.NombreCompleto.Trim();
        responsable.CorreoElectronico = correo;
        responsable.Activo = request.Activo;

        _responsableRepository.Update(responsable);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var totalTareas = await _tareaRepository.CountAsync(t => t.ResponsableId == id, cancellationToken);
        var totalProyectos = await _proyectoResponsableRepository.CountAsync(a => a.ResponsableId == id, cancellationToken);

        return new ResponsableDto(
            responsable.Id,
            responsable.NombreCompleto,
            responsable.CorreoElectronico,
            responsable.Activo,
            totalTareas,
            totalProyectos,
            responsable.CreadoEnUtc);
    }

    public async Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var responsable = await _responsableRepository.GetByIdAsync(id, cancellationToken);
        if (responsable is null)
        {
            return false;
        }

        _responsableRepository.Delete(responsable);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
