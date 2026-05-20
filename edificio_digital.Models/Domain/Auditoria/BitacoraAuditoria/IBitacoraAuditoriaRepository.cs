namespace edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;

public interface IBitacoraAuditoriaRepository
{
    Task<IReadOnlyList<BitacoraAuditoria>> ListAsync(
        string? tabla = null,
        Guid? actorUsuarioId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);
}
