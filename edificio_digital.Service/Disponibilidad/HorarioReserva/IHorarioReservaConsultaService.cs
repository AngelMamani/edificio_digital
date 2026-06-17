using edificio_digital.Models.Disponibilidad.HorarioReserva;
using edificio_digital.Models.Domain.Reservas.Reservas;

namespace edificio_digital.Service.Disponibilidad.HorarioReserva;

// Consulta y validación del horario de reserva configurado (franjas + disponibilidad por ambiente).
public interface IHorarioReservaConsultaService
{
    Task<HorarioReservaConsultaDto> ConsultarAsync(
        Guid ambienteId,
        DateOnly fecha,
        CancellationToken cancellationToken = default);

    Task<string?> ValidarReservaContraHorarioAsync(
        Reserva reserva,
        CancellationToken cancellationToken = default);
}
