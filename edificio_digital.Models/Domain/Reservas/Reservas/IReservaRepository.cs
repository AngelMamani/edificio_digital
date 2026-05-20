namespace edificio_digital.Models.Domain.Reservas.Reservas;

public interface IReservaRepository
{
    Task<IReadOnlyList<Reserva>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default);
}
