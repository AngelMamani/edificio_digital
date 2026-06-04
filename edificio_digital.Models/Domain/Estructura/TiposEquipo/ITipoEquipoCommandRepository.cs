namespace edificio_digital.Models.Domain.Estructura.TiposEquipo;

public interface ITipoEquipoCommandRepository
{
    Task AddAsync(TipoEquipo tipo, CancellationToken cancellationToken = default);

    Task UpdateAsync(TipoEquipo tipo, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
