namespace edificio_digital.Models.Domain.Reservas.PrioridadesReserva;

public interface IPrioridadReservaQueryRepository
{
    Task<PrioridadReserva?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PrioridadReserva?> GetActivaPorRolAsync(Guid rolId, CancellationToken cancellationToken = default);

    Task<PrioridadReserva?> GetActivaPorTipoUsuarioAsync(
        string tipoUsuario,
        CancellationToken cancellationToken = default);
}
