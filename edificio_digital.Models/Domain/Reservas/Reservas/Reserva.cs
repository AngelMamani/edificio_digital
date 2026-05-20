namespace edificio_digital.Models.Domain.Reservas.Reservas;

// Solicitud de reserva de ambiente (RF11). Tabla BD: reservas.reservas.
public class Reserva
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid SolicitanteId { get; set; }
    public Guid? DependenciaSolicitanteId { get; set; }
    public string TipoReserva { get; set; } = ReservaTipos.Puntual;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public TimeOnly? HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
    public string TipoFranja { get; set; } = ReservaTiposFranja.HorarioEspecifico;
    public string? ReglaRecurrencia { get; set; }
    public string Estado { get; set; } = ReservaEstados.Pendiente;
    public int PrioridadAplicada { get; set; }
    public string Motivo { get; set; } = string.Empty;

    public static string NormalizarMotivo(string motivo) =>
        motivo.Trim();

    public static string NormalizarTipoReserva(string tipo) =>
        tipo.Trim().ToUpperInvariant();

    public static string NormalizarTipoFranja(string tipo) =>
        tipo.Trim().ToUpperInvariant();

    public static string NormalizarEstado(string estado) =>
        estado.Trim().ToUpperInvariant();

    public static string? ValidarEstadoValor(string estado) =>
        ReservaEstados.EsValido(estado) ? null : $"El estado '{estado}' no es válido.";

    public bool PermiteGestionCalendario =>
        Estado is ReservaEstados.Aprobada or ReservaEstados.EnUso;

    public string? ValidarDatosBasicos()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (SolicitanteId == Guid.Empty)
            return "El solicitante es obligatorio.";

        if (string.IsNullOrWhiteSpace(TipoReserva))
            return "El tipo de reserva es obligatorio.";

        if (!ReservaTipos.EsValido(TipoReserva))
            return "El tipo de reserva no es válido.";

        if (FechaInicio == default || FechaFin == default)
            return "Las fechas de inicio y fin son obligatorias.";

        if (FechaFin < FechaInicio)
            return "La fecha de fin no puede ser anterior a la de inicio.";

        if (string.IsNullOrWhiteSpace(TipoFranja))
            return "El tipo de franja es obligatorio.";

        if (!ReservaTiposFranja.EsValido(TipoFranja))
            return "El tipo de franja no es válido.";

        if (TipoFranja == ReservaTiposFranja.HorarioEspecifico)
        {
            if (HoraInicio is null || HoraFin is null)
                return "Debe indicar hora de inicio y fin para franja horaria específica.";

            if (HoraFin <= HoraInicio)
                return "La hora de fin debe ser posterior a la hora de inicio.";
        }
        else if (HoraInicio is not null || HoraFin is not null)
            return "Para reserva de todo el día no debe indicar horas.";

        if (TipoReserva == ReservaTipos.Recurrente && string.IsNullOrWhiteSpace(ReglaRecurrencia))
            return "La regla de recurrencia es obligatoria para reservas recurrentes.";

        if (ReglaRecurrencia is not null && ReglaRecurrencia.Length > 200)
            return "La regla de recurrencia no puede superar 200 caracteres.";

        if (string.IsNullOrWhiteSpace(Estado))
            return "El estado de la reserva es obligatorio.";

        if (!ReservaEstados.EsValido(Estado))
            return "El estado de la reserva no es válido.";

        if (PrioridadAplicada < 0)
            return "La prioridad aplicada no puede ser negativa.";

        if (string.IsNullOrWhiteSpace(Motivo))
            return "El motivo de la reserva es obligatorio.";

        if (Motivo.Length > 250)
            return "El motivo no puede superar 250 caracteres.";

        return null;
    }
}
