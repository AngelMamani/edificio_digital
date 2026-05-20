namespace edificio_digital.Models.Domain.Auditoria.HistorialLogin;

// Intentos de autenticación (RF15). Tabla BD: auditoria.historial_login. Sin FK a usuarios.
public class HistorialLogin
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string UsuarioIntentado { get; set; } = string.Empty;
    public bool Exitoso { get; set; }
    public string? Causa { get; set; }
    public string? DetalleError { get; set; }
    public string? DireccionIp { get; set; }
    public string? AgenteUsuario { get; set; }

    public static string NormalizarUsuarioIntentado(string usuario) =>
        usuario.Trim();

    public string? ValidarRegistro()
    {
        if (FechaHora == default)
            return "La fecha y hora del intento son obligatorias.";

        if (string.IsNullOrWhiteSpace(UsuarioIntentado))
            return "El usuario intentado es obligatorio.";

        if (UsuarioIntentado.Length > 200)
            return "El usuario intentado no puede superar 200 caracteres.";

        if (!Exitoso && string.IsNullOrWhiteSpace(Causa) && string.IsNullOrWhiteSpace(DetalleError))
            return "Debe indicar causa o detalle cuando el login no es exitoso.";

        if (Causa is not null && Causa.Length > 250)
            return "La causa no puede superar 250 caracteres.";

        if (DireccionIp is not null && DireccionIp.Length > 50)
            return "La dirección IP no puede superar 50 caracteres.";

        if (AgenteUsuario is not null && AgenteUsuario.Length > 250)
            return "El agente de usuario no puede superar 250 caracteres.";

        return null;
    }
}
