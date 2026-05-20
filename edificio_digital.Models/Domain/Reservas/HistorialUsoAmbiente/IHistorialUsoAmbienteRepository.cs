namespace edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;

public interface IHistorialUsoAmbienteRepository
{
    Task<IReadOnlyList<HistorialUsoAmbiente>> ListAsync(
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        Guid? reservaId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default);
}
