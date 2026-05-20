namespace edificio_digital.Models.Domain.Seguridad.Permisos;

public interface IPermisoRepository
{
    Task<IReadOnlyList<Permiso>> ListAsync(
        string? recurso = null,
        CancellationToken cancellationToken = default);
}
