namespace edificio_digital.Models.Domain.Estructura.Pisos;

public interface IPisoQueryRepository
{
    Task<Piso?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumeroEnEdificioAsync(
        Guid edificioId,
        int numero,
        Guid? excludePisoId = null,
        CancellationToken cancellationToken = default);

    Task<bool> TieneAmbientesEnPisoAsync(Guid pisoId, CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetEdificioIdsConPisosAsync(CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetPisoIdsConAmbientesAsync(CancellationToken cancellationToken = default);
}
