using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.Pisos;

namespace edificio_digital.Service.Estructura.Pisos;

// Contrato de pisos (RF01). Pisos dentro de un edificio.
public interface IPisoService
{
    // Lista pisos; edificioId opcional; soloActivos filtra vigentes.
    Task<IReadOnlyList<PisoListItemDto>> ListAsync(
        Guid? edificioId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);

    // Detalle por id; null si no existe.
    Task<PisoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Alta: edificio activo, datos válidos y número único dentro del edificio.
    Task<PisoOperationResultDto> CreateAsync(
        CrearPisoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Actualiza edificio, número, nombre y activo.
    Task<PisoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarPisoRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Activa o desactiva sin borrar (baja lógica).
    Task<PisoOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<PisoOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>Crea pisos 1..totalPisos que falten en el edificio.</summary>
    Task<PisoOperationResultDto> EnsurePisosForEdificioAsync(
        Guid edificioId,
        int totalPisos,
        CancellationToken cancellationToken = default);

    /// <summary>Actualiza total en edificio y genera pisos 1..N.</summary>
    Task<PisoOperationResultDto> SincronizarPisosAsync(
        SincronizarPisosRequestDto request,
        CancellationToken cancellationToken = default);
}
