using edificio_digital.Models.Domain.Seguridad.Roles;
using edificio_digital.Models.Domain.Seguridad.Permisos;
using edificio_digital.Models.Domain.Seguridad.RolesPermisos;
using edificio_digital.Models.Seguridad.RolesPermisos;

namespace edificio_digital.Service.Seguridad.RolesPermisos;

// Casos de uso de la tabla puente roles_permisos.
public class RolPermisoService(
    IRolPermisoRepository rolPermisoRepository,
    IRolPermisoQueryRepository rolPermisoQueryRepository,
    IRolPermisoCommandRepository rolPermisoCommandRepository,
    IRolQueryRepository rolQueryRepository,
    IPermisoQueryRepository permisoQueryRepository) : IRolPermisoService
{
    public async Task<IReadOnlyList<RolPermisoListItemDto>> ListAsync(
        Guid? rolId = null,
        Guid? permisoId = null,
        CancellationToken cancellationToken = default)
    {
        var items = await rolPermisoRepository.ListAsync(rolId, permisoId, cancellationToken);
        return items.Select(ToListItemDto).ToList();
    }

    public async Task<RolPermisoOperationResultDto> AsignarAsync(
        AsignarPermisoRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await rolQueryRepository.GetByIdAsync(request.RolId, cancellationToken) is null)
            return Fail("El rol no existe.");

        if (await permisoQueryRepository.GetByIdAsync(request.PermisoId, cancellationToken) is null)
            return Fail("El permiso no existe.");

        if (await rolPermisoQueryRepository.ExistsAsignacionAsync(
                request.RolId, request.PermisoId, cancellationToken: cancellationToken))
            return Fail("El permiso ya está asignado a ese rol.");

        var asignacion = new RolPermiso
        {
            Id = Guid.NewGuid(),
            RolId = request.RolId,
            PermisoId = request.PermisoId
        };

        var validationError = asignacion.ValidarAsignacion();
        if (validationError is not null)
            return Fail(validationError);

        await rolPermisoCommandRepository.AddAsync(asignacion, cancellationToken);

        return new RolPermisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Permiso asignado al rol correctamente.",
            RolPermisoId = asignacion.Id
        };
    }

    public async Task<RolPermisoOperationResultDto> QuitarAsync(
        Guid rolPermisoId,
        CancellationToken cancellationToken = default)
    {
        if (await rolPermisoQueryRepository.GetByIdAsync(rolPermisoId, cancellationToken) is null)
            return Fail("Asignación rol-permiso no encontrada.");

        await rolPermisoCommandRepository.RemoveAsync(rolPermisoId, cancellationToken);

        return new RolPermisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Permiso quitado del rol correctamente.",
            RolPermisoId = rolPermisoId
        };
    }

    public async Task<RolPermisoOperationResultDto> ReemplazarPermisosDelRolAsync(
        Guid rolId,
        ReemplazarPermisosRolRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await rolQueryRepository.GetByIdAsync(rolId, cancellationToken) is null)
            return Fail("El rol no existe.");

        foreach (var permisoId in request.PermisoIds.Distinct())
        {
            if (await permisoQueryRepository.GetByIdAsync(permisoId, cancellationToken) is null)
                return Fail($"El permiso '{permisoId}' no existe.");
        }

        await rolPermisoCommandRepository.ReemplazarPermisosDelRolAsync(
            rolId,
            request.PermisoIds.Distinct().ToList(),
            cancellationToken);

        return new RolPermisoOperationResultDto
        {
            IsSuccess = true,
            Message = "Permisos del rol actualizados correctamente."
        };
    }

    private static RolPermisoListItemDto ToListItemDto(RolPermiso rp) => new()
    {
        Id = rp.Id,
        RolId = rp.RolId,
        PermisoId = rp.PermisoId
    };

    private static RolPermisoOperationResultDto Fail(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}
