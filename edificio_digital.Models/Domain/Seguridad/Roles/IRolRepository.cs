namespace edificio_digital.Models.Domain.Seguridad.Roles;

public interface IRolRepository
{
    Task<IReadOnlyList<Rol>> ListAsync(CancellationToken cancellationToken = default);
}
