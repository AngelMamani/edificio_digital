namespace edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;

// Puerto de escritura: alta, edición y marcar disponible/no disponible.
public interface IDisponibilidadAmbienteCommandRepository
{
    Task AddAsync(DisponibilidadAmbiente disponibilidad, CancellationToken cancellationToken = default);

    Task UpdateAsync(DisponibilidadAmbiente disponibilidad, CancellationToken cancellationToken = default);

    Task SetDisponibleAsync(Guid disponibilidadId, bool disponible, CancellationToken cancellationToken = default);
}
