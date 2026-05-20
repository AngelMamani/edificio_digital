namespace edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;

// Puerto de lectura: listado del historial de cambios de tipo por ambiente.
public interface IHistorialTipoAmbienteRepository
{
    Task<IReadOnlyList<HistorialTipoAmbiente>> ListAsync(
        Guid? ambienteId = null,
        CancellationToken cancellationToken = default);
}
