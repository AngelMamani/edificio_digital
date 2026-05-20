namespace edificio_digital.Models.Domain.Seguridad.Roles;

// Rol del sistema (RF13). Tabla BD: usuario.roles.
public class Rol
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public string? ValidarDatosBasicos()
    {
        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código del rol es obligatorio.";

        if (Codigo.Length > 100)
            return "El código no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre del rol es obligatorio.";

        if (Nombre.Length > 150)
            return "El nombre no puede superar 150 caracteres.";

        return null;
    }
}
