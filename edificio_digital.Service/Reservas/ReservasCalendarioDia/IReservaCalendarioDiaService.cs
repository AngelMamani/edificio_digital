using edificio_digital.Models.Reservas.ReservasCalendarioDia;

namespace edificio_digital.Service.Reservas.ReservasCalendarioDia;

// Contrato de detalle diario/horario del calendario de reservas (RF11).
public interface IReservaCalendarioDiaService
{
    Task<IReadOnlyList<ReservaCalendarioDiaListItemDto>> ListAsync(
        Guid? reservaId = null,
        Guid? ambienteId = null,
        DateOnly? fecha = null,
        CancellationToken cancellationToken = default);

    Task<ReservaCalendarioDiaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ReservaCalendarioDiaOperationResultDto> CreateAsync(
        CrearReservaCalendarioDiaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ReservaCalendarioDiaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarReservaCalendarioDiaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ReservaCalendarioDiaOperationResultDto> CambiarEstadoAsync(
        Guid id,
        string estado,
        CancellationToken cancellationToken = default);
}
