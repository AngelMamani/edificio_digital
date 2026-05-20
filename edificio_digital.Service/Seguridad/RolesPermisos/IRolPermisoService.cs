using edificio_digital.Models.Seguridad.RolesPermisos;

namespace edificio_digital.Service.Seguridad.RolesPermisos;

// Contrato de asignación rol ↔ permiso (tabla seguridad.roles_permisos).
public interface IRolPermisoService
{
    Task<IReadOnlyList<RolPermisoListItemDto>> ListAsync(
        Guid? rolId = null,
        Guid? permisoId = null,
        CancellationToken cancellationToken = default);

    Task<RolPermisoOperationResultDto> AsignarAsync(
        AsignarPermisoRolRequestDto request,
        CancellationToken cancellationToken = default);

    Task<RolPermisoOperationResultDto> QuitarAsync(
        Guid rolPermisoId,
        CancellationToken cancellationToken = default);

    Task<RolPermisoOperationResultDto> ReemplazarPermisosDelRolAsync(
        Guid rolId,
        ReemplazarPermisosRolRequestDto request,
        CancellationToken cancellationToken = default);
}
