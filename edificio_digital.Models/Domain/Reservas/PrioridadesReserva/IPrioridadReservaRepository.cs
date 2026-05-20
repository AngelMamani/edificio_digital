namespace edificio_digital.Models.Domain.Reservas.PrioridadesReserva;

public interface IPrioridadReservaRepository
{
    Task<IReadOnlyList<PrioridadReserva>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default);
}
