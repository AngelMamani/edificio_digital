namespace edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;

// Puerto de consultas puntuales sobre registros de historial.
public interface IHistorialTipoAmbienteQueryRepository
{
    Task<HistorialTipoAmbiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
