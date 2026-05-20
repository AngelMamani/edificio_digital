namespace edificio_digital.Models.Domain.Seguridad.RolesPermisos;

public interface IRolPermisoCommandRepository
{
    Task AddAsync(RolPermiso asignacion, CancellationToken cancellationToken = default);

    Task RemoveAsync(Guid rolPermisoId, CancellationToken cancellationToken = default);

    Task ReemplazarPermisosDelRolAsync(
        Guid rolId,
        IReadOnlyList<Guid> permisoIds,
        CancellationToken cancellationToken = default);
}
