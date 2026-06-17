using edificio_digital.Models.Auditoria.BitacoraAuditoria;

namespace edificio_digital.Service.Auditoria.BitacoraAuditoria;

// Contrato de bitácora por tabla/registro (RF15, append-only).
public interface IBitacoraAuditoriaService
{
    Task<IReadOnlyList<BitacoraAuditoriaListItemDto>> ListAsync(
        string? tabla = null,
        Guid? actorUsuarioId = null,
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);

    Task<bool> PerteneceADependenciaAsync(
        Guid id,
        Guid dependenciaId,
        CancellationToken cancellationToken = default);

    Task<BitacoraAuditoriaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<BitacoraAuditoriaOperationResultDto> RegistrarAsync(
        RegistrarBitacoraAuditoriaRequestDto request,
        CancellationToken cancellationToken = default);
}
