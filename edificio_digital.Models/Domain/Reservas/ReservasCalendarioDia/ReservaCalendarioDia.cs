namespace edificio_digital.Models.Domain.Reservas.ReservasCalendarioDia;

// Detalle diario/horario materializado de una reserva (calendario). Tabla BD: reservas.reservas_calendario_dia.
public class ReservaCalendarioDia
{
    public Guid Id { get; set; }
    public Guid ReservaId { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public string Estado { get; set; } = Reservas.ReservaEstados.Pendiente;

    public static string NormalizarEstado(string estado) =>
        estado.Trim().ToUpperInvariant();

    public static string? ValidarEstadoValor(string estado) =>
        Reservas.ReservaEstados.EsValido(estado) ? null : $"El estado '{estado}' no es válido.";

    public string? ValidarDatosBasicos()
    {
        if (ReservaId == Guid.Empty)
            return "La reserva es obligatoria.";

        if (Fecha == default)
            return "La fecha del calendario es obligatoria.";

        if (HoraFin <= HoraInicio)
            return "La hora de fin debe ser posterior a la hora de inicio.";

        if (string.IsNullOrWhiteSpace(Estado))
            return "El estado del día es obligatorio.";

        if (!Reservas.ReservaEstados.EsValido(Estado))
            return "El estado del día no es válido.";

        return null;
    }
}
