using edificio_digital.Models.Domain.Estructura.Ambientes;

namespace edificio_digital.Models.Domain.Recursos.HistorialTipoAmbiente;

// Registro inmutable de cambio de tipo de un ambiente (RF09). Tabla DER: recursos.historial_tipo_ambiente.
public class HistorialTipoAmbiente
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public string TipoAnterior { get; set; } = string.Empty;
    public string TipoNuevo { get; set; } = string.Empty;
    public string MotivoCambio { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; }

    public static string NormalizarTipo(string tipo) =>
        tipo.Trim().ToUpperInvariant();

    public static string NormalizarMotivo(string motivo) =>
        motivo.Trim();

    // Reglas al registrar un cambio de tipo (sin modificar registros existentes).
    public string? ValidarRegistro()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (string.IsNullOrWhiteSpace(TipoAnterior))
            return "El tipo anterior es obligatorio.";

        if (TipoAnterior.Length > 50)
            return "El tipo anterior no puede superar 50 caracteres.";

        if (!AmbienteTipos.EsValido(TipoAnterior))
            return $"El tipo anterior '{TipoAnterior}' no es válido.";

        if (string.IsNullOrWhiteSpace(TipoNuevo))
            return "El tipo nuevo es obligatorio.";

        if (TipoNuevo.Length > 50)
            return "El tipo nuevo no puede superar 50 caracteres.";

        if (!AmbienteTipos.EsValido(TipoNuevo))
            return $"El tipo nuevo '{TipoNuevo}' no es válido.";

        if (string.Equals(TipoAnterior, TipoNuevo, StringComparison.OrdinalIgnoreCase))
            return "El tipo nuevo debe ser distinto del tipo anterior.";

        if (string.IsNullOrWhiteSpace(MotivoCambio))
            return "El motivo del cambio es obligatorio.";

        if (MotivoCambio.Length > 200)
            return "El motivo no puede superar 200 caracteres.";

        if (FechaCambio == default)
            return "La fecha del cambio es obligatoria.";

        return null;
    }
}
