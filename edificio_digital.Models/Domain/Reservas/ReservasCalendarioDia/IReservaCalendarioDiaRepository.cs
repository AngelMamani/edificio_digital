namespace edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;

public interface IReservaCalendarioDiaRepository
{
    Task<IReadOnlyList<ReservaCalendarioDia>> ListAsync(
        Guid? reservaId = null,
        Guid? ambienteId = null,
        DateOnly? fecha = null,
        CancellationToken cancellationToken = default);
}
