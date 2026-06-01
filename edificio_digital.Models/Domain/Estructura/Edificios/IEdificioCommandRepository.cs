namespace edificio_digital.Models.Domain.Estructura.Edificios;

public interface IEdificioCommandRepository
{
    Task AddAsync(Edificio edificio, CancellationToken cancellationToken = default);

    Task UpdateAsync(Edificio edificio, CancellationToken cancellationToken = default);

    Task SetActivoAsync(Guid edificioId, bool activo, CancellationToken cancellationToken = default);

    Task SetTotalPisosAsync(Guid edificioId, int totalPisos, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid edificioId, CancellationToken cancellationToken = default);
}
