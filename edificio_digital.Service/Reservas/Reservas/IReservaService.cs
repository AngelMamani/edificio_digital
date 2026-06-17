using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Reservas.Reservas;

namespace edificio_digital.Service.Reservas.Reservas;

// Contrato de solicitudes y gestión de reservas (RF08).
public interface IReservaService
{
    Task<IReadOnlyList<ReservaListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? solicitanteId = null,
        Guid? dependenciaAmbienteId = null,
        string? estado = null,
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default);

    Task<ReservaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> CreateAsync(
        CrearReservaRequestDto request,
        Guid solicitanteId,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarReservaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> CambiarEstadoAdministradorAsync(
        Guid id,
        CambiarEstadoReservaRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> CancelarPorSolicitanteAsync(
        Guid id,
        Guid solicitanteId,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<bool> PuedeGestionarReservaAsync(
        Guid reservaId,
        Guid? dependenciaAdminId,
        CancellationToken cancellationToken = default);
}
