using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Models.Domain.Auditoria.BitacoraAuditoria;

// Bitácora de cambios por tabla/registro (RF15). Tabla BD: auditoria.bitacora_auditoria.
public class BitacoraAuditoria
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Tabla { get; set; } = string.Empty;
    public string RegistroId { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? ValoresAnterioresJson { get; set; }
    public string? ValoresNuevosJson { get; set; }
    public string? DireccionIp { get; set; }
    public string? AgenteUsuario { get; set; }
    public Guid? ActorUsuarioId { get; set; }

    public static string NormalizarTabla(string tabla) =>
        tabla.Trim().ToLowerInvariant();

    public static string NormalizarAccion(string accion) =>
        accion.Trim().ToUpperInvariant();

    // Registro append-only al persistir un evento de auditoría.
    public string? ValidarRegistro()
    {
        if (FechaHora == default)
            return "La fecha y hora del evento son obligatorias.";

        if (string.IsNullOrWhiteSpace(Tabla))
            return "La tabla auditada es obligatoria.";

        if (Tabla.Length > 100)
            return "La tabla no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(RegistroId))
            return "El identificador del registro es obligatorio.";

        if (RegistroId.Length > 100)
            return "El identificador del registro no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(Accion))
            return "La acción es obligatoria.";

        if (Accion.Length > 50)
            return "La acción no puede superar 50 caracteres.";

        if (!AuditoriaAcciones.EsValida(Accion))
            return "La acción de auditoría no es válida.";

        if (DireccionIp is not null && DireccionIp.Length > 50)
            return "La dirección IP no puede superar 50 caracteres.";

        if (AgenteUsuario is not null && AgenteUsuario.Length > 250)
            return "El agente de usuario no puede superar 250 caracteres.";

        return null;
    }
}
