namespace edificio_digital.Models.Domain.Estructura.Pisos;

public interface IPisoCommandRepository
{
    Task AddAsync(Piso piso, CancellationToken cancellationToken = default);

    Task UpdateAsync(Piso piso, CancellationToken cancellationToken = default);

    Task SetActivoAsync(Guid pisoId, bool activo, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid pisoId, CancellationToken cancellationToken = default);

    Task DeleteAllByEdificioAsync(Guid edificioId, CancellationToken cancellationToken = default);
}
