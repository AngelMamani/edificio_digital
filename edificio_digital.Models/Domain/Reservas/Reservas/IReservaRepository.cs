namespace edificio_digital.Models.Domain.Reservas.Reservas;

public interface IReservaRepository
{
    Task<IReadOnlyList<Reserva>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        Guid? dependenciaAmbienteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reserva>> ListBloqueantesEnRangoAsync(
        Guid ambienteId,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid? excluirReservaId = null,
        CancellationToken cancellationToken = default);
}
