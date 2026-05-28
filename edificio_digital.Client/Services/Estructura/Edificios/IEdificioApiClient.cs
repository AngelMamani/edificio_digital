using edificio_digital.Models.Estructura.Edificios;

namespace edificio_digital.Client.Services.Estructura.Edificios;

public interface IEdificioApiClient
{
    Task<IReadOnlyList<EdificioListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);

    Task<EdificioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<EdificioApiResult> CreateAsync(CrearEdificioRequestDto request, CancellationToken cancellationToken = default);

    Task<EdificioApiResult> UpdateAsync(Guid id, ActualizarEdificioRequestDto request, CancellationToken cancellationToken = default);

    Task<EdificioApiResult> DesactivarAsync(Guid id, CancellationToken cancellationToken = default);

    Task<EdificioApiResult> ActivarAsync(Guid id, EdificioListItemDto edificio, CancellationToken cancellationToken = default);

    Task<EdificioApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
