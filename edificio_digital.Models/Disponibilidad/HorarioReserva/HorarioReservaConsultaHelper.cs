using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Models.Disponibilidad.HorarioReserva;

public static class HorarioReservaConsultaHelper
{
    public static string FormatearVentanas(IReadOnlyList<HorarioReservaVentanaDto> ventanas) =>
        string.Join(" · ", ventanas.Select(v => $"{v.HoraInicio}–{v.HoraFin}"));

    public static (TimeOnly Inicio, TimeOnly Fin)? RangoTodoElDia(IReadOnlyList<HorarioReservaVentanaDto> ventanas)
    {
        TimeOnly? min = null;
        TimeOnly? max = null;

        foreach (var ventana in ventanas)
        {
            if (!FranjaHorariaHoras.TryParse(ventana.HoraInicio, out var inicio)
                || !FranjaHorariaHoras.TryParse(ventana.HoraFin, out var fin))
                continue;

            min = min is null || inicio < min ? inicio : min;
            max = max is null || fin > max ? fin : max;
        }

        return min is null || max is null ? null : (min.Value, max.Value);
    }
}
