using edificio_digital.Models.Disponibilidad.HorarioReserva;
using edificio_digital.Models.Domain.Disponibilidad;
using edificio_digital.Models.Domain.Disponibilidad.DisponibilidadesAmbiente;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Domain.Reservas.Reservas;

namespace edificio_digital.Service.Disponibilidad.HorarioReserva;

public class HorarioReservaConsultaService(
    IDisponibilidadAmbienteRepository disponibilidadRepository,
    IFranjaHorariaQueryRepository franjaQueryRepository,
    IFranjaHorariaRepository franjaRepository) : IHorarioReservaConsultaService
{
    public async Task<HorarioReservaConsultaDto> ConsultarAsync(
        Guid ambienteId,
        DateOnly fecha,
        CancellationToken cancellationToken = default)
    {
        var diaSemana = HorarioReservaVentana.DiaSemanaDesdeFecha(fecha);
        var ventanas = await ListarVentanasDominioAsync(ambienteId, fecha, diaSemana, cancellationToken);

        return new HorarioReservaConsultaDto
        {
            AmbienteId = ambienteId,
            Fecha = fecha,
            DiaSemana = diaSemana,
            DiaSemanaNombre = FranjaHorariaDiasSemana.Nombre(diaSemana),
            Ventanas = ventanas
                .Select(v => new HorarioReservaVentanaDto
                {
                    HoraInicio = v.Inicio.ToString("HH:mm"),
                    HoraFin = v.Fin.ToString("HH:mm")
                })
                .ToList()
        };
    }

    public async Task<string?> ValidarReservaContraHorarioAsync(
        Reserva reserva,
        CancellationToken cancellationToken = default)
    {
        for (var fecha = reserva.FechaInicio; fecha <= reserva.FechaFin; fecha = fecha.AddDays(1))
        {
            var diaSemana = HorarioReservaVentana.DiaSemanaDesdeFecha(fecha);
            var ventanas = await ListarVentanasDominioAsync(reserva.AmbienteId, fecha, diaSemana, cancellationToken);

            if (ventanas.Count == 0)
            {
                return $"El ambiente no tiene horario de reserva para {FranjaHorariaDiasSemana.Nombre(diaSemana)} " +
                       $"({fecha:dd/MM/yyyy}).";
            }

            if (reserva.TipoFranja == ReservaTiposFranja.TodoElDia)
                continue;

            if (reserva.HoraInicio is null || reserva.HoraFin is null)
                return "Debe indicar hora de inicio y fin dentro del horario de reserva.";

            if (!HorarioReservaVentana.EstaDentroDeAlgunaVentana(
                    reserva.HoraInicio.Value,
                    reserva.HoraFin.Value,
                    ventanas))
            {
                var permitido = HorarioReservaVentana.FormatearVentanas(ventanas);
                return $"El horario solicitado no está dentro del horario de reserva permitido ({permitido}).";
            }
        }

        return null;
    }

    private async Task<List<HorarioReservaVentana.Ventana>> ListarVentanasDominioAsync(
        Guid ambienteId,
        DateOnly fecha,
        int diaSemana,
        CancellationToken cancellationToken)
    {
        var disponibilidades = await disponibilidadRepository.ListAsync(
            ambienteId,
            soloDisponibles: true,
            vigenteEn: fecha,
            cancellationToken: cancellationToken);

        var ventanas = new List<HorarioReservaVentana.Ventana>();

        foreach (var disponibilidad in disponibilidades)
        {
            var franja = await franjaQueryRepository.GetByIdAsync(disponibilidad.FranjaHorariaId, cancellationToken);
            if (franja is null || franja.DiaSemana != diaSemana)
                continue;

            ventanas.Add(new HorarioReservaVentana.Ventana(franja.HoraInicio, franja.HoraFin));
        }

        if (ventanas.Count == 0)
            ventanas = await ListarVentanasGlobalesAsync(diaSemana, cancellationToken);

        return ventanas
            .OrderBy(v => v.Inicio)
            .ToList();
    }

    // Sin vínculo ambiente↔horario para ese día, aplica el catálogo global (horario de reservas del admin).
    private async Task<List<HorarioReservaVentana.Ventana>> ListarVentanasGlobalesAsync(
        int diaSemana,
        CancellationToken cancellationToken)
    {
        var franjas = await franjaRepository.ListAsync(diaSemana, cancellationToken);
        return franjas
            .Select(f => new HorarioReservaVentana.Ventana(f.HoraInicio, f.HoraFin))
            .OrderBy(v => v.Inicio)
            .ToList();
    }
}
