namespace edificio_digital.Models.Domain.Reservas.Reservas;

public static class ReservaTransicionesEstado
{
    public static string? ValidarCambioAdministrador(string estadoActual, string estadoNuevo)
    {
        estadoActual = Reserva.NormalizarEstado(estadoActual);
        estadoNuevo = Reserva.NormalizarEstado(estadoNuevo);

        if (estadoActual == estadoNuevo)
            return null;

        var permitido = (estadoActual, estadoNuevo) switch
        {
            (ReservaEstados.Pendiente, ReservaEstados.Aprobada) => true,
            (ReservaEstados.Pendiente, ReservaEstados.Rechazada) => true,
            (ReservaEstados.Aprobada, ReservaEstados.EnUso) => true,
            (ReservaEstados.Aprobada, ReservaEstados.Cancelada) => true,
            (ReservaEstados.EnUso, ReservaEstados.Finalizada) => true,
            _ => false
        };

        return permitido
            ? null
            : $"No se puede cambiar la reserva de {estadoActual} a {estadoNuevo}.";
    }

    public static string? ValidarCancelacionSolicitante(string estadoActual)
    {
        var estado = Reserva.NormalizarEstado(estadoActual);
        return estado == ReservaEstados.Pendiente
            ? null
            : "Solo puede cancelar reservas en estado pendiente.";
    }
}
