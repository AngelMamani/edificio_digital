using edificio_digital.Models.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;

public static class FranjaHorariaDisplayLabels
{
    public static string Dia(int diaSemana) => FranjaHorariaDiasSemana.Nombre(diaSemana);

    public static string Horario(TimeOnly inicio, TimeOnly fin) =>
        $"{inicio:HH:mm} – {fin:HH:mm}";

    public static string Resumen(FranjaHorariaListItemDto f) =>
        $"{Dia(f.DiaSemana)} · {Horario(f.HoraInicio, f.HoraFin)}";

    public static int DuracionMinutos(TimeOnly inicio, TimeOnly fin) =>
        (int)(fin - inicio).TotalMinutes;
}
