namespace edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;

public static class HistorialUsoAmbienteTipos
{
    public const string Reserva = "RESERVA";
    public const string UsoLibre = "USO_LIBRE";
    public const string Mantenimiento = "MANTENIMIENTO";
    public const string Otro = "OTRO";

    public static bool EsValido(string tipoUso) =>
        tipoUso is Reserva or UsoLibre or Mantenimiento or Otro;
}
