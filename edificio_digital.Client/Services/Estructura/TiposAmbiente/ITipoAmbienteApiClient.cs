using edificio_digital.Models.Estructura.TiposAmbiente;

namespace edificio_digital.Client.Services.Estructura.TiposAmbiente;

public interface ITipoAmbienteApiClient
{
    Task<IReadOnlyList<TipoAmbienteListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<TipoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TipoAmbienteApiResult> CreateAsync(
        CrearTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<TipoAmbienteApiResult> UpdateAsync(
        Guid id,
        ActualizarTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<TipoAmbienteApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
