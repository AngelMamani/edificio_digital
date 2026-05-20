namespace edificio_digital.Models.Domain.Estructura.Pisos;

public interface IPisoQueryRepository
{
    Task<Piso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumeroEnEdificioAsync(
        Guid edificioId,
        int numero,
        Guid? excludePisoId = null,
        CancellationToken cancellationToken = default);
}
