using edificio_digital.Models.Reservas.PrioridadesReserva;

namespace edificio_digital.Service.Reservas.PrioridadesReserva;

// Contrato de reglas de prioridad y antelación (RF11).
public interface IPrioridadReservaService
{
    Task<IReadOnlyList<PrioridadReservaListItemDto>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default);

    Task<PrioridadReservaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PrioridadReservaOperationResultDto> CreateAsync(
        CrearPrioridadReservaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<PrioridadReservaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarPrioridadReservaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<PrioridadReservaOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        CancellationToken cancellationToken = default);
}
