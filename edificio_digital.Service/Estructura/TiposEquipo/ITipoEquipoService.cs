using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.TiposEquipo;

namespace edificio_digital.Service.Estructura.TiposEquipo;

public interface ITipoEquipoService
{
    Task<IReadOnlyList<TipoEquipoListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<TipoEquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TipoEquipoOperationResultDto> CreateAsync(
        CrearTipoEquipoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<TipoEquipoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarTipoEquipoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<TipoEquipoOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
