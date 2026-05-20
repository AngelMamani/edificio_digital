namespace edificio_digital.Models.Domain.Reservas.Reservas;

public static class ReservaTipos
{
    public const string Puntual = "PUNTUAL";
    public const string RangoDias = "RANGO_DIAS";
    public const string Recurrente = "RECURRENTE";

    public static bool EsValido(string tipo) =>
        tipo is Puntual or RangoDias or Recurrente;
}
