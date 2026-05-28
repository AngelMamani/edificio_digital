namespace edificio_digital.Models.Domain.Estructura.Sedes;

public interface ISedeQueryRepository
{
    Task<Sede?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeSedeId = null,
        CancellationToken cancellationToken = default);

}
