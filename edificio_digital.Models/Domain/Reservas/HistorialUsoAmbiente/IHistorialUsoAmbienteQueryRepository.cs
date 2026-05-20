namespace edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;

public interface IHistorialUsoAmbienteQueryRepository
{
    Task<HistorialUsoAmbiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExisteUsoAbiertoPorAmbienteAsync(
        Guid ambienteId,
        Guid? excludeRegistroId = null,
        CancellationToken cancellationToken = default);
}
