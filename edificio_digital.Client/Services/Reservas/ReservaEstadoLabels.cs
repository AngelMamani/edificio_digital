using edificio_digital.Models.Reservas.Reservas;
using Domain = edificio_digital.Models.Domain.Reservas.Reservas;

namespace edificio_digital.Client.Services.Reservas;

public static class ReservaEstadoLabels
{
    public static string Formatear(string estado) =>
        estado.ToUpperInvariant() switch
        {
            Domain.ReservaEstados.Pendiente => "Pendiente",
            Domain.ReservaEstados.Aprobada => "Aprobada",
            Domain.ReservaEstados.Rechazada => "Rechazada",
            Domain.ReservaEstados.Cancelada => "Cancelada",
            Domain.ReservaEstados.EnUso => "En uso",
            Domain.ReservaEstados.Finalizada => "Finalizada",
            _ => estado
        };

    public static string BadgeCss(string estado) =>
        estado.ToUpperInvariant() switch
        {
            Domain.ReservaEstados.Pendiente => "warning",
            Domain.ReservaEstados.Aprobada => "success",
            Domain.ReservaEstados.Rechazada => "danger",
            Domain.ReservaEstados.Cancelada => "secondary",
            Domain.ReservaEstados.EnUso => "info",
            Domain.ReservaEstados.Finalizada => "secondary",
            _ => "secondary"
        };

    public static string FormatearHorario(ReservaListItemDto r)
    {
        if (r.HoraInicio is not null && r.HoraFin is not null)
            return $"{r.HoraInicio:HH\\:mm} – {r.HoraFin:HH\\:mm}";

        if (r.TipoFranja.Equals(Domain.ReservaTiposFranja.TodoElDia, StringComparison.OrdinalIgnoreCase))
            return "Todo el día (horario según fecha)";

        return "—";
    }

    public static string FormatearFechas(ReservaListItemDto r) =>
        r.FechaInicio == r.FechaFin
            ? r.FechaInicio.ToString("dd/MM/yyyy")
            : $"{r.FechaInicio:dd/MM/yyyy} – {r.FechaFin:dd/MM/yyyy}";
}
