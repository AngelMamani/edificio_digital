using edificio_digital.Models.Disponibilidad.HorarioReserva;

namespace edificio_digital.Client.Services.Disponibilidad.HorarioReserva;

public interface IHorarioReservaApiClient
{
    Task<HorarioReservaConsultaDto?> ConsultarSolicitanteAsync(
        Guid ambienteId,
        DateOnly fecha,
        CancellationToken cancellationToken = default);

    Task<HorarioReservaConsultaDto?> ConsultarAdminAsync(
        Guid ambienteId,
        DateOnly fecha,
        CancellationToken cancellationToken = default);
}
