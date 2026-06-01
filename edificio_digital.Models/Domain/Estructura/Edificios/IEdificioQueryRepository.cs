namespace edificio_digital.Models.Domain.Estructura.Edificios;

public interface IEdificioQueryRepository
{
    Task<Edificio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoEnSedeAsync(
        Guid sedeId,
        string codigo,
        Guid? excludeEdificioId = null,
        CancellationToken cancellationToken = default);

    Task<bool> TieneEdificiosEnSedeAsync(Guid sedeId, CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetSedeIdsConEdificiosAsync(CancellationToken cancellationToken = default);

    Task<bool> TienePisosEnEdificioAsync(Guid edificioId, CancellationToken cancellationToken = default);

    Task<bool> TieneAmbientesEnEdificioAsync(Guid edificioId, CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetEdificioIdsConPisosAsync(CancellationToken cancellationToken = default);

    Task<HashSet<Guid>> GetEdificioIdsConAmbientesAsync(CancellationToken cancellationToken = default);
}
