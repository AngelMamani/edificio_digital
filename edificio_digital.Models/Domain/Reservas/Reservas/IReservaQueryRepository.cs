namespace edificio_digital.Models.Domain.Reservas.Reservas;

public interface IReservaQueryRepository
{
    Task<Reserva?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
