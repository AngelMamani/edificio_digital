namespace edificio_digital.Models.Domain.Estructura.Ambientes;

public interface IAmbienteQueryRepository
{
    Task<Ambiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoEnPisoAsync(
        Guid pisoId,
        string codigo,
        Guid? excludeAmbienteId = null,
        CancellationToken cancellationToken = default);

    Task<bool> TieneReservasEnAmbienteAsync(Guid ambienteId, CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetAmbienteIdsConReservasAsync(CancellationToken cancellationToken = default);
}
