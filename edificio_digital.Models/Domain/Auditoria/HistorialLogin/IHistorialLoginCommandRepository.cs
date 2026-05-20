namespace edificio_digital.Models.Domain.Auditoria.HistorialLogin;

public interface IHistorialLoginCommandRepository
{
    Task AddAsync(HistorialLogin registro, CancellationToken cancellationToken = default);
}
