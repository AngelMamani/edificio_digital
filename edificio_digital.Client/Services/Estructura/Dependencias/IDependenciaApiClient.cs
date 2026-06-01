using edificio_digital.Models.Estructura.Dependencias;

namespace edificio_digital.Client.Services.Estructura.Dependencias;

public interface IDependenciaApiClient
{
    Task<IReadOnlyList<DependenciaListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivas = false,
        CancellationToken cancellationToken = default);

    Task<DependenciaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<DependenciaApiResult> CreateAsync(CrearDependenciaRequestDto request, CancellationToken cancellationToken = default);

    Task<DependenciaApiResult> UpdateAsync(
        Guid id,
        ActualizarDependenciaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<DependenciaApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default);
}
