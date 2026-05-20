namespace edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;

public interface IHistorialConfiguracionQueryRepository
{
    Task<HistorialConfiguracion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
