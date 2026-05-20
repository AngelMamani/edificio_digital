using edificio_digital.Models.Domain.Seguridad.Permisos;
using edificio_digital.Models.Seguridad.Permisos;

namespace edificio_digital.Service.Seguridad.Permisos;

// Casos de uso del catálogo de permisos recurso + acción.
public class PermisoService(
    IPermisoRepository permisoRepository,
    IPermisoQueryRepository permisoQueryRepository,
    IPermisoCommandRepository permisoCommandRepository) : IPermisoService
{
    public async Task<IReadOnlyList<PermisoListItemDto>> ListAsync(
        string? recurso = null,
        CancellationToken cancellationToken = default)
    {
        var recursoFiltro = string.IsNullOrWhiteSpace(recurso)
            ? null
            : Permiso.NormalizarRecurso(recurso);

        var permisos = await permisoRepository.ListAsync(recursoFiltro, cancellationToken);
        return permisos.Select(ToListItemDto).ToList();
    }

    public async Task<PermisoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var permiso = await permisoQueryRepository.GetByIdAsync(id, cancellationToken);
        return permiso is null ? null : ToDetailDto(permiso);
    }

    public async Task<PermisoOperationResultDto> CreateAsync(
        CrearPermisoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var permiso = new Permiso
        {
            Id = Guid.NewGuid(),
            Codigo = Permiso.NormalizarCodigo(request.Codigo),
            Recurso = Permiso.NormalizarRecurso(request.Recurso),
            Accion = Permiso.NormalizarAccion(request.Accion)
        };

        var validationError = permiso.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await permisoQueryRepository.ExistsByCodigoAsync(permiso.Codigo, cancellationToken: cancellationToken))
            return Fail("Ya existe un permiso con ese código.");

        await permisoCommandRepository.AddAsync(permiso, cancellationToken);

        return new PermisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Permiso creado correctamente.",
            PermisoId = permiso.Id
        };
    }

    public async Task<PermisoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarPermisoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await permisoQueryRepository.GetByIdAsync(id, cancellationToken) is null)
            return Fail("Permiso no encontrado.");

        var permiso = new Permiso
        {
            Id = id,
            Codigo = Permiso.NormalizarCodigo(request.Codigo),
            Recurso = Permiso.NormalizarRecurso(request.Recurso),
            Accion = Permiso.NormalizarAccion(request.Accion)
        };

        var validationError = permiso.ValidarDatosBasicos();
        if (validationError is not null)
            return Fail(validationError);

        if (await permisoQueryRepository.ExistsByCodigoAsync(permiso.Codigo, id, cancellationToken))
            return Fail("Ya existe otro permiso con ese código.");

        await permisoCommandRepository.UpdateAsync(permiso, cancellationToken);

        return new PermisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Permiso actualizado correctamente.",
            PermisoId = id
        };
    }

    private static PermisoListItemDto ToListItemDto(Permiso p) => new()
    {
        Id = p.Id,
        Codigo = p.Codigo,
        Recurso = p.Recurso,
        Accion = p.Accion
    };

    private static PermisoDetailDto ToDetailDto(Permiso p) => new()
    {
        Id = p.Id,
        Codigo = p.Codigo,
        Recurso = p.Recurso,
        Accion = p.Accion
    };

    private static PermisoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
