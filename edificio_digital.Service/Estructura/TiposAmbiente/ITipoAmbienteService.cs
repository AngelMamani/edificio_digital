using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.TiposAmbiente;

namespace edificio_digital.Service.Estructura.TiposAmbiente;

public interface ITipoAmbienteService
{
    Task<IReadOnlyList<TipoAmbienteListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<TipoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TipoAmbienteOperationResultDto> CreateAsync(
        CrearTipoAmbienteRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<TipoAmbienteOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarTipoAmbienteRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<TipoAmbienteOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
