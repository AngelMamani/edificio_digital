namespace edificio_digital.Models.Domain.Estructura.Edificios;

/// <summary>
/// Edificio dentro de una sede (RF01 — infraestructura física).
/// Tabla DER: <c>edificios</c>. Índice único: (sede_id, codigo).
/// </summary>
public class Edificio
{
    public Guid Id { get; set; }
    public Guid SedeId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public string? ValidarDatosBasicos()
    {
        if (SedeId == Guid.Empty)
            return "La sede es obligatoria.";

        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código del edificio es obligatorio.";

        if (Codigo.Length > 50)
            return "El código no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre del edificio es obligatorio.";

        if (Nombre.Length > 150)
            return "El nombre no puede superar 150 caracteres.";

        return null;
    }
}
