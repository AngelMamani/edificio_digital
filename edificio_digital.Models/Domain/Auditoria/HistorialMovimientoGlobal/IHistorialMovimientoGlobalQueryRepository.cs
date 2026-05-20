namespace edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;

public interface IHistorialMovimientoGlobalQueryRepository
{
    Task<HistorialMovimientoGlobal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
