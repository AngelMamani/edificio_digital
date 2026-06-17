using edificio_digital.Models.Domain.Common;

namespace edificio_digital.Models.Domain.Estructura.Sedes;

/// <summary>
/// Sede institucional (RF01 — base del árbol sede → edificio → piso → ambiente).
/// Tabla DER: <c>sedes</c>.
/// </summary>
public class Sede : IRegistroAuditable
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime? CreadoEn { get; set; }
    public Guid? CreadoPorUsuarioId { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public string? ValidarDatosBasicos()
    {
        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código de la sede es obligatorio.";

        if (Codigo.Length > 50)
            return "El código no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre de la sede es obligatorio.";

        if (Nombre.Length > 150)
            return "El nombre no puede superar 150 caracteres.";

        if (Direccion is not null && Direccion.Length > 250)
            return "La dirección no puede superar 250 caracteres.";

        return null;
    }
}
