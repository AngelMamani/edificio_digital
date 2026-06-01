namespace edificio_digital.Models.Domain.Estructura.Ambientes;

public interface IAmbienteCommandRepository
{
    Task AddAsync(Ambiente ambiente, CancellationToken cancellationToken = default);

    Task UpdateAsync(Ambiente ambiente, CancellationToken cancellationToken = default);

    Task SetEstadoAsync(Guid ambienteId, string estado, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid ambienteId, CancellationToken cancellationToken = default);
}
