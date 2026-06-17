namespace edificio_digital.Models.Domain.Reservas.Reservas;

public static class ReservaEstados
{
    public const string Pendiente = "PENDIENTE";
    public const string Aprobada = "APROBADA";
    public const string Rechazada = "RECHAZADA";
    public const string Cancelada = "CANCELADA";
    public const string EnUso = "EN_USO";
    public const string Finalizada = "FINALIZADA";

    public static bool EsValido(string estado) =>
        estado is Pendiente or Aprobada or Rechazada or Cancelada or EnUso or Finalizada;

    public static bool BloqueaDisponibilidad(string estado) =>
        estado is Pendiente or Aprobada or EnUso;
}
