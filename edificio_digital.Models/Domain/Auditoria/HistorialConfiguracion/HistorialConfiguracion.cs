using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;

// Cambios de configuración del sistema (RF15). Tabla BD: auditoria.historial_configuracion.
public class HistorialConfiguracion
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public string ClaveConfiguracion { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? EjecutadoPor { get; set; }
    public string? Observacion { get; set; }

    public static string NormalizarModulo(string modulo) =>
        modulo.Trim().ToUpperInvariant();

    public static string NormalizarClave(string clave) =>
        clave.Trim();

    public static string NormalizarAccion(string accion) =>
        accion.Trim().ToUpperInvariant();

    public string? ValidarRegistro()
    {
        if (FechaHora == default)
            return "La fecha y hora del cambio son obligatorias.";

        if (string.IsNullOrWhiteSpace(Modulo))
            return "El módulo es obligatorio.";

        if (Modulo.Length > 100)
            return "El módulo no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(ClaveConfiguracion))
            return "La clave de configuración es obligatoria.";

        if (ClaveConfiguracion.Length > 150)
            return "La clave no puede superar 150 caracteres.";

        if (string.IsNullOrWhiteSpace(Accion))
            return "La acción es obligatoria.";

        if (Accion.Length > 50)
            return "La acción no puede superar 50 caracteres.";

        if (!AuditoriaAcciones.EsValida(Accion))
            return "La acción no es válida.";

        if (EjecutadoPor is not null && EjecutadoPor.Length > 150)
            return "El ejecutor no puede superar 150 caracteres.";

        if (Observacion is not null && Observacion.Length > 500)
            return "La observación no puede superar 500 caracteres.";

        return null;
    }
}
