namespace edificio_digital.Models.Domain.Estructura.TiposAmbiente;

/// <summary>
/// Catálogo de tipos de ambiente (aula, laboratorio, etc.). Tabla: <c>tipos_ambiente</c>.
/// El ambiente guarda <see cref="Codigo"/> en su campo tipo.
/// </summary>
public class TipoAmbiente
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public static string NormalizarNombreComparacion(string nombre) =>
        nombre.Trim().ToUpperInvariant();

    public string? ValidarDatosBasicos()
    {
        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código del tipo es obligatorio.";

        if (Codigo.Length > 50)
            return "El código no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre del tipo es obligatorio.";

        if (Nombre.Length > 100)
            return "El nombre no puede superar 100 caracteres.";

        return null;
    }
}
