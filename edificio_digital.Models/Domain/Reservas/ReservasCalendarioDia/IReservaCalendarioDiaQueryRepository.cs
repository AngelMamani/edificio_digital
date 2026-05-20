namespace edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;

public interface IReservaCalendarioDiaQueryRepository
{
    Task<ReservaCalendarioDia?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
