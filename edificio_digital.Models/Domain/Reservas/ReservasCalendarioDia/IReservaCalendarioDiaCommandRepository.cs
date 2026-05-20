namespace edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;

public interface IReservaCalendarioDiaCommandRepository
{
    Task AddAsync(ReservaCalendarioDia dia, CancellationToken cancellationToken = default);

    Task UpdateAsync(ReservaCalendarioDia dia, CancellationToken cancellationToken = default);

    Task SetEstadoAsync(Guid calendarioDiaId, string estado, CancellationToken cancellationToken = default);
}
