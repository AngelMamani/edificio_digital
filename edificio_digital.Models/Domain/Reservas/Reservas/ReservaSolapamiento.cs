namespace edificio_digital.Models.Domain.Reservas.Reservas;

/// <summary>
/// Detecta solapamiento entre una reserva existente y un rango solicitado (RF06).
/// </summary>
public static class ReservaSolapamiento
{
    public static bool EsConflicto(
        Reserva existente,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        TimeOnly? horaInicio,
        TimeOnly? horaFin,
        string tipoFranja)
    {
        if (!ReservaEstados.BloqueaDisponibilidad(existente.Estado))
            return false;

        if (existente.FechaFin < fechaInicio || existente.FechaInicio > fechaFin)
            return false;

        if (tipoFranja == ReservaTiposFranja.TodoElDia
            || existente.TipoFranja == ReservaTiposFranja.TodoElDia)
            return true;

        if (horaInicio is null || horaFin is null
            || existente.HoraInicio is null || existente.HoraFin is null)
            return true;

        return existente.HoraInicio < horaFin && horaInicio < existente.HoraFin;
    }
}
