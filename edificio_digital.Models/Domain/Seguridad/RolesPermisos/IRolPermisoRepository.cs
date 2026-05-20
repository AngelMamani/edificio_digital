namespace edificio_digital.Models.Domain.Seguridad.RolesPermisos;

public interface IRolPermisoRepository
{
    Task<IReadOnlyList<RolPermiso>> ListAsync(
        Guid? rolId = null,
        Guid? permisoId = null,
        CancellationToken cancellationToken = default);
}
