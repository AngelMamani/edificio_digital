namespace edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;

public interface IBitacoraAuditoriaQueryRepository
{
    Task<BitacoraAuditoria?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
