using edificio_digital.Models.Estructura.TiposEquipo;

namespace edificio_digital.Client.Services.Estructura.TiposEquipo;

public interface ITipoEquipoApiClient
{
    Task<IReadOnlyList<TipoEquipoListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<TipoEquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TipoEquipoApiResult> CreateAsync(
        CrearTipoEquipoRequestDto request,
        CancellationToken cancellationToken = default);

    Task<TipoEquipoApiResult> UpdateAsync(
        Guid id,
        ActualizarTipoEquipoRequestDto request,
        CancellationToken cancellationToken = default);

    Task<TipoEquipoApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
