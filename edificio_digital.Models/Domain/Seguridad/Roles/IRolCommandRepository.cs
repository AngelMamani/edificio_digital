namespace edificio_digital.Models.Domain.Seguridad.Roles;

public interface IRolCommandRepository
{
    Task AddAsync(Rol rol, CancellationToken cancellationToken = default);

    Task UpdateAsync(Rol rol, CancellationToken cancellationToken = default);
}
