using edificio_digital.Models.Reservas.Reservas;

namespace edificio_digital.Service.Reservas.Reservas;

// Contrato de solicitudes y gestión de reservas (RF11).
public interface IReservaService
{
    Task<IReadOnlyList<ReservaListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default);

    Task<ReservaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> CreateAsync(
        CrearReservaRequestDto request,
        Guid solicitanteId,
        CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarReservaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoReservaRequestDto request,
        CancellationToken cancellationToken = default);
}
