using System.Text.RegularExpressions;

namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Parseo de horas HH:mm desde formularios y JSON (evita fallos TimeOnly en WASM).
public static partial class FranjaHorariaHoras
{
    public const string PatronHora = @"^([01]?\d|2[0-3]):[0-5]\d$";

    public static bool TryParse(string? texto, out TimeOnly hora)
    {
        hora = default;
        if (string.IsNullOrWhiteSpace(texto))
            return false;

        var normalizado = Normalizar(texto);
        return !string.IsNullOrEmpty(normalizado) && TimeOnly.TryParse(normalizado, out hora);
    }

    public static string Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return string.Empty;

        var t = texto.Trim();
        if (t.Length == 5 && HoraCorta().IsMatch(t))
            return t;

        if (TimeOnly.TryParse(t, out var hora))
            return hora.ToString("HH:mm");

        return string.Empty;
    }

    public static string? ValidarFormato(string? texto, string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return $"La {nombreCampo} es obligatoria.";

        if (!TryParse(texto, out _))
            return $"La {nombreCampo} debe tener formato HH:mm (ej. 08:00).";

        return null;
    }

    [GeneratedRegex(PatronHora)]
    private static partial Regex HoraCorta();
}
