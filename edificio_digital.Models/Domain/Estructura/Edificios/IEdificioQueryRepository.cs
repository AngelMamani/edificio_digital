namespace edificio_digital.Models.Domain.Estructura.Edificios;

public interface IEdificioQueryRepository
{
    Task<Edificio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoEnSedeAsync(
        Guid sedeId,
        string codigo,
        Guid? excludeEdificioId = null,
        CancellationToken cancellationToken = default);
}
