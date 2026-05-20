namespace edificio_digital.Models.Domain.Seguridad.Roles;

public interface IRolQueryRepository
{
    Task<Rol?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Rol?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeRolId = null,
        CancellationToken cancellationToken = default);
}
