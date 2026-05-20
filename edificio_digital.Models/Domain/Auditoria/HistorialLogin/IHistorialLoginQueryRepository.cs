namespace edificio_digital.Models.Domain.Auditoria.HistorialLogin;

public interface IHistorialLoginQueryRepository
{
    Task<HistorialLogin?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
