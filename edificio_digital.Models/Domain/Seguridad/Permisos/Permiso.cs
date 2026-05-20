namespace edificio_digital.Models.Domain.Seguridad.Permisos;

// Permiso granular recurso + acción (RF13). Tabla BD: seguridad.permisos.
public class Permiso
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Recurso { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarRecurso(string recurso) =>
        recurso.Trim().ToUpperInvariant();

    public static string NormalizarAccion(string accion) =>
        accion.Trim().ToUpperInvariant();

    public string? ValidarDatosBasicos()
    {
        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código del permiso es obligatorio.";

        if (Codigo.Length > 100)
            return "El código no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(Recurso))
            return "El recurso es obligatorio.";

        if (Recurso.Length > 100)
            return "El recurso no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(Accion))
            return "La acción es obligatoria.";

        if (Accion.Length > 100)
            return "La acción no puede superar 100 caracteres.";

        return null;
    }
}
