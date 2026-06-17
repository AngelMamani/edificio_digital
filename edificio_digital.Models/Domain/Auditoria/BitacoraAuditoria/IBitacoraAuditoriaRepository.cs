namespace edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;

public interface IBitacoraAuditoriaRepository
{
    Task<IReadOnlyList<BitacoraAuditoria>> ListAsync(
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
}
