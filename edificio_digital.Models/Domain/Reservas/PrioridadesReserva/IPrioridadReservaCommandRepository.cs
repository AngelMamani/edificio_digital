namespace edificio_digital.Models.Domain.Reservas.PrioridadesReserva;

public interface IPrioridadReservaCommandRepository
{
    Task AddAsync(PrioridadReserva prioridad, CancellationToken cancellationToken = default);

    Task UpdateAsync(PrioridadReserva prioridad, CancellationToken cancellationToken = default);

    Task SetActivoAsync(Guid prioridadId, bool activo, CancellationToken cancellationToken = default);
}
