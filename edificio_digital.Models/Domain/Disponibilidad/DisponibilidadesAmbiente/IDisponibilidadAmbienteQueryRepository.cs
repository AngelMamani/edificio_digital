namespace edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;

// Puerto de consultas puntuales sobre disponibilidades.
public interface IDisponibilidadAmbienteQueryRepository
{
    Task<DisponibilidadAmbiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
