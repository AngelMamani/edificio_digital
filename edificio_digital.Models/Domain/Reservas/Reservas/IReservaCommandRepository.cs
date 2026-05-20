namespace edificio_digital.Models.Domain.Reservas.Reservas;

public interface IReservaCommandRepository
{
    Task AddAsync(Reserva reserva, CancellationToken cancellationToken = default);

    Task UpdateAsync(Reserva reserva, CancellationToken cancellationToken = default);

    Task SetEstadoAsync(Guid reservaId, string estado, CancellationToken cancellationToken = default);
}
