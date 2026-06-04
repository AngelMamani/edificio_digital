namespace edificio_digital.Models.Domain.Estructura.TiposEquipo;

public interface ITipoEquipoRepository
{
    Task<IReadOnlyList<TipoEquipo>> ListAsync(CancellationToken cancellationToken = default);
}
