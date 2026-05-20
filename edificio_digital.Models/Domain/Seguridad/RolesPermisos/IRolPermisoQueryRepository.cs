namespace edificio_digital.Models.Domain.Seguridad.RolesPermisos;

public interface IRolPermisoQueryRepository
{
    Task<RolPermiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsignacionAsync(
        Guid rolId,
        Guid permisoId,
        Guid? excludeRolPermisoId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> ListPermisoIdsPorRolAsync(
        Guid rolId,
        CancellationToken cancellationToken = default);
}
