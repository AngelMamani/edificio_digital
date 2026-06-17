namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Convención del DER: día de la semana 1 (lunes) a 7 (domingo).
public static class FranjaHorariaDiasSemana
{
    public const int Minimo = 1;
    public const int Maximo = 7;

    public static bool EsValido(int diaSemana) =>
        diaSemana is >= Minimo and <= Maximo;

    public static string Nombre(int diaSemana) => diaSemana switch
    {
        1 => "Lunes",
        2 => "Martes",
        3 => "Miércoles",
        4 => "Jueves",
        5 => "Viernes",
        6 => "Sábado",
        7 => "Domingo",
        _ => $"Día {diaSemana}"
    };

    public static IReadOnlyList<(int Valor, string Nombre)> Opciones() =>
        Enumerable.Range(Minimo, Maximo).Select(d => (d, Nombre(d))).ToList();
}
