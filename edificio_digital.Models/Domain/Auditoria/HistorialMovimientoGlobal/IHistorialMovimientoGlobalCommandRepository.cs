namespace edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;

public interface IHistorialMovimientoGlobalCommandRepository
{
    Task AddAsync(HistorialMovimientoGlobal registro, CancellationToken cancellationToken = default);
}
