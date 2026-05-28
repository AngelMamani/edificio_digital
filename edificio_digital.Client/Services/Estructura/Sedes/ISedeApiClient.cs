using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Client.Services.Estructura.Sedes;

public interface ISedeApiClient
{
    Task<IReadOnlyList<SedeListItemDto>> ListAsync(bool soloActivas, CancellationToken cancellationToken = default);

    Task<SedeDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SedeApiResult> CreateAsync(CrearSedeRequestDto request, CancellationToken cancellationToken = default);

    Task<SedeApiResult> UpdateAsync(Guid id, ActualizarSedeRequestDto request, CancellationToken cancellationToken = default);

    Task<SedeApiResult> DesactivarAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SedeApiResult> ActivarAsync(Guid id, SedeListItemDto sede, CancellationToken cancellationToken = default);

    Task<SedeApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
