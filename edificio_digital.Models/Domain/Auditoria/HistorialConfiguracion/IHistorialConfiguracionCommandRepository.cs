namespace edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;

public interface IHistorialConfiguracionCommandRepository
{
    Task AddAsync(HistorialConfiguracion registro, CancellationToken cancellationToken = default);
}
