using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Client.Services.Estructura.Ambientes;

public interface IAmbienteApiClient
{
    Task<IReadOnlyList<AmbienteListItemDto>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default);

    Task<AmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<AmbienteApiResult> CreateAsync(CrearAmbienteRequestDto request, CancellationToken cancellationToken = default);

    Task<AmbienteApiResult> UpdateAsync(
        Guid id,
        ActualizarAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<AmbienteApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
