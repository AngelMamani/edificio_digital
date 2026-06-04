namespace edificio_digital.Models.Domain.Estructura.TiposAmbiente;

public interface ITipoAmbienteRepository
{
    Task<IReadOnlyList<TipoAmbiente>> ListAsync(CancellationToken cancellationToken = default);
}
