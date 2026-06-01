using edificio_digital.Models.Estructura.Pisos;

namespace edificio_digital.Client.Services.Estructura.Pisos;

public interface IPisoApiClient
{
    Task<IReadOnlyList<PisoListItemDto>> ListAsync(
        Guid? edificioId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);

    Task<PisoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PisoApiResult> CreateAsync(CrearPisoRequestDto request, CancellationToken cancellationToken = default);

    Task<PisoApiResult> SincronizarAsync(SincronizarPisosRequestDto request, CancellationToken cancellationToken = default);

    Task<PisoApiResult> UpdateAsync(Guid id, ActualizarPisoRequestDto request, CancellationToken cancellationToken = default);

    Task<PisoApiResult> DesactivarAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PisoApiResult> ActivarAsync(Guid id, PisoListItemDto piso, CancellationToken cancellationToken = default);

    Task<PisoApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
