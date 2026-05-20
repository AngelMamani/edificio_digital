namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Convención del DER: día de la semana 1 (lunes) a 7 (domingo).
public static class FranjaHorariaDiasSemana
{
    public const int Minimo = 1;
    public const int Maximo = 7;

    public static bool EsValido(int diaSemana) =>
        diaSemana is >= Minimo and <= Maximo;
}
