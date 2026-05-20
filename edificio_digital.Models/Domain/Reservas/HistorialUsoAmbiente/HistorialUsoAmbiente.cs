namespace edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;

// Trazabilidad de uso real del ambiente (RF10/RF12). Tabla BD: reservas.historial_uso_ambiente.
public class HistorialUsoAmbiente
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid? UsuarioId { get; set; }
    public Guid? ReservaId { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime? Fin { get; set; }
    public string TipoUso { get; set; } = HistorialUsoAmbienteTipos.Reserva;
    public string? Observacion { get; set; }

    public static string? NormalizarObservacion(string? observacion) =>
        string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();

    public static string NormalizarTipoUso(string tipoUso) =>
        tipoUso.Trim().ToUpperInvariant();

    public bool UsoAbierto =>
        Fin is null;

    public string? ValidarRegistroInicio()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (Inicio == default)
            return "La fecha de inicio es obligatoria.";

        if (Fin is not null)
            return "Un registro nuevo no debe tener fecha de fin.";

        if (string.IsNullOrWhiteSpace(TipoUso))
            return "El tipo de uso es obligatorio.";

        if (!HistorialUsoAmbienteTipos.EsValido(TipoUso))
            return "El tipo de uso no es válido.";

        if (Observacion is not null && Observacion.Length > 500)
            return "La observación no puede superar 500 caracteres.";

        return null;
    }

    public string? ValidarCierre(DateTime fin, string? observacion)
    {
        if (!UsoAbierto)
            return "El uso del ambiente ya está cerrado.";

        if (fin == default)
            return "La fecha de fin es obligatoria.";

        if (fin < Inicio)
            return "La fecha de fin no puede ser anterior al inicio.";

        if (observacion is not null && observacion.Length > 500)
            return "La observación no puede superar 500 caracteres.";

        return null;
    }
}
