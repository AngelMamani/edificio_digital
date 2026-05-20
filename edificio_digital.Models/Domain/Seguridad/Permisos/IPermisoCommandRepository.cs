namespace edificio_digital.Models.Domain.Seguridad.Permisos;

public interface IPermisoCommandRepository
{
    Task AddAsync(Permiso permiso, CancellationToken cancellationToken = default);

    Task UpdateAsync(Permiso permiso, CancellationToken cancellationToken = default);
}
