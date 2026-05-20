namespace edificio_digital.Models.Domain.Seguridad.Permisos;

public interface IPermisoQueryRepository
{
    Task<Permiso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludePermisoId = null,
        CancellationToken cancellationToken = default);
}
