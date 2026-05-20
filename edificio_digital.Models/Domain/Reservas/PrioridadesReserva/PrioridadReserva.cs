namespace edificio_digital.Models.Domain.Reservas.PrioridadesReserva;

// Regla de prioridad y antelación para reservas (por rol o tipo de usuario). Tabla BD: seguridad.prioridades_reserva.
public class PrioridadReserva
{
    public Guid Id { get; set; }
    public Guid? RolId { get; set; }
    public string? TipoUsuario { get; set; }
    public int NivelPrioridad { get; set; }
    public int AntelacionHoras { get; set; }
    public bool Activo { get; set; } = true;

    public static string? NormalizarTipoUsuario(string? tipo) =>
        string.IsNullOrWhiteSpace(tipo) ? null : tipo.Trim().ToUpperInvariant();

    // Debe definirse criterio por rol o por tipo de usuario (no ambos vacíos).
    public string? ValidarDatosBasicos()
    {
        if (RolId is null && string.IsNullOrWhiteSpace(TipoUsuario))
            return "Debe indicar un rol o un tipo de usuario para la prioridad.";

        if (TipoUsuario is not null && TipoUsuario.Length > 50)
            return "El tipo de usuario no puede superar 50 caracteres.";

        if (NivelPrioridad <= 0)
            return "El nivel de prioridad debe ser mayor que cero.";

        if (AntelacionHoras < 0)
            return "La antelación en horas no puede ser negativa.";

        return null;
    }
}
