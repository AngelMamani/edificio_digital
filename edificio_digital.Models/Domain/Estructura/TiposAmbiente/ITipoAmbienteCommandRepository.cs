namespace edificio_digital.Models.Domain.Estructura.TiposAmbiente;

public interface ITipoAmbienteCommandRepository
{
    Task AddAsync(TipoAmbiente tipo, CancellationToken cancellationToken = default);

    Task UpdateAsync(TipoAmbiente tipo, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
