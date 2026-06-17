namespace edificio_digital.Models.Domain.Reservas.Reservas;

// Límites de fechas al solicitar reservas (anticipación máxima configurable).
public static class ReservaPlazos
{
    public const int MaxAnticipacionDias = 30;

    public static DateOnly FechaMaximaReservable(DateOnly hoy) =>
        hoy.AddDays(MaxAnticipacionDias);

    public static string? ValidarRangoFechas(DateOnly fechaInicio, DateOnly fechaFin, DateOnly hoy)
    {
        if (fechaInicio < hoy)
            return "La fecha de inicio no puede ser anterior a hoy.";

        if (fechaFin < fechaInicio)
            return "La fecha de fin no puede ser anterior a la de inicio.";

        var maxima = FechaMaximaReservable(hoy);
        if (fechaInicio > maxima)
            return $"Solo puedes reservar hasta {MaxAnticipacionDias} días de anticipación.";

        if (fechaFin > maxima)
            return $"La fecha de fin no puede superar {maxima:dd/MM/yyyy} ({MaxAnticipacionDias} días de anticipación).";

        return null;
    }
}
