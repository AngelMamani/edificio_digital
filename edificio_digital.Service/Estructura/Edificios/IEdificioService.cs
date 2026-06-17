using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.Edificios;

namespace edificio_digital.Service.Estructura.Edificios;

// Contrato de edificios (RF01). Edificios dentro de una sede.
public interface IEdificioService
{
    // Lista edificios; sedeId opcional; soloActivos filtra vigentes.
    Task<IReadOnlyList<EdificioListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);

    // Detalle por id; null si no existe.
    Task<EdificioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Alta: sede activa, datos válidos y código único dentro de la sede.
    Task<EdificioOperationResultDto> CreateAsync(
        CrearEdificioRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Actualiza sede, código, nombre y activo.
    Task<EdificioOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarEdificioRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Activa o desactiva sin borrar (baja lógica).
    Task<EdificioOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<EdificioOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
