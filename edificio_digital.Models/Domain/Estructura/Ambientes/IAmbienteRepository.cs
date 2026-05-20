namespace edificio_digital.Models.Domain.Estructura.Ambientes;

public interface IAmbienteRepository
{
    Task<IReadOnlyList<Ambiente>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default);
}
