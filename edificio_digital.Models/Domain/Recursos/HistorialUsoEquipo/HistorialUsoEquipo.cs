namespace edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;

// Registro de uso de un equipo en un ambiente (RF10). Tabla DER: recursos.historial_uso_equipo.
public class HistorialUsoEquipo
{
    public Guid Id { get; set; }
    public Guid EquipoId { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid? UsuarioId { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime? Fin { get; set; }
    public string? Motivo { get; set; }

    public static string? NormalizarMotivo(string? motivo) =>
        string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();

    // Uso sin fecha de fin = sesión abierta.
    public bool UsoAbierto =>
        Fin is null;

    // Reglas al iniciar un registro de uso.
    public string? ValidarRegistroInicio()
    {
        if (EquipoId == Guid.Empty)
            return "El equipo es obligatorio.";

        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (Inicio == default)
            return "La fecha de inicio es obligatoria.";

        if (Fin is not null)
            return "Un registro nuevo no debe tener fecha de fin.";

        if (Motivo is not null && Motivo.Length > 250)
            return "El motivo no puede superar 250 caracteres.";

        return null;
    }

    // Reglas al cerrar un uso abierto.
    public string? ValidarCierre(DateTime fin, string? motivo)
    {
        if (!UsoAbierto)
            return "El uso del equipo ya está cerrado.";

        if (fin == default)
            return "La fecha de fin es obligatoria.";

        if (fin < Inicio)
            return "La fecha de fin no puede ser anterior al inicio.";

        if (motivo is not null && motivo.Length > 250)
            return "El motivo no puede superar 250 caracteres.";

        return null;
    }
}
