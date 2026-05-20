using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;

// Trazabilidad transversal de entidades (RF15). Tabla BD: auditoria.historial_movimiento_global.
public class HistorialMovimientoGlobal
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Entidad { get; set; } = string.Empty;
    public string? EntidadId { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? CreadoPor { get; set; }
    public string? ModificadoPor { get; set; }
    public string? EliminadoPor { get; set; }
    public string? Motivo { get; set; }
    public string? DetalleJson { get; set; }

    public static string NormalizarEntidad(string entidad) =>
        entidad.Trim().ToUpperInvariant();

    public static string NormalizarAccion(string accion) =>
        accion.Trim().ToUpperInvariant();

    public string? ValidarRegistro()
    {
        if (FechaHora == default)
            return "La fecha y hora del movimiento son obligatorias.";

        if (string.IsNullOrWhiteSpace(Entidad))
            return "La entidad es obligatoria.";

        if (Entidad.Length > 100)
            return "La entidad no puede superar 100 caracteres.";

        if (EntidadId is not null && EntidadId.Length > 100)
            return "El identificador de entidad no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(Accion))
            return "La acción es obligatoria.";

        if (Accion.Length > 50)
            return "La acción no puede superar 50 caracteres.";

        if (!AuditoriaAcciones.EsValida(Accion))
            return "La acción no es válida.";

        if (Motivo is not null && Motivo.Length > 250)
            return "El motivo no puede superar 250 caracteres.";

        return null;
    }
}
