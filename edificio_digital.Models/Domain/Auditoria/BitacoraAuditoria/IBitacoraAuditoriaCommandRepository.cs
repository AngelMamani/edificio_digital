namespace edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;

public interface IBitacoraAuditoriaCommandRepository
{
    Task AddAsync(BitacoraAuditoria registro, CancellationToken cancellationToken = default);
}
