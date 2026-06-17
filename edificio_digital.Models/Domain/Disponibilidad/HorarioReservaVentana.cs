namespace edificio_digital.Models.Domain.Disponibilidad;

// Reglas puras: ventanas permitidas de reserva según horario configurado (RF08/RF09).
public static class HorarioReservaVentana
{
    public readonly record struct Ventana(TimeOnly Inicio, TimeOnly Fin);

    public static int DiaSemanaDesdeFecha(DateOnly fecha) =>
        fecha.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)fecha.DayOfWeek;

    public static bool EstaDentroDeAlgunaVentana(
        TimeOnly inicio,
        TimeOnly fin,
        IReadOnlyList<Ventana> ventanas) =>
        ventanas.Any(v => inicio >= v.Inicio && fin <= v.Fin);

    public static string FormatearVentanas(IReadOnlyList<Ventana> ventanas) =>
        string.Join(", ", ventanas.Select(v => $"{v.Inicio:HH:mm}–{v.Fin:HH:mm}"));
}
