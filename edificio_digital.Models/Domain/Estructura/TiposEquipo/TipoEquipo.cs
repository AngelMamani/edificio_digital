using edificio_digital.Models.Domain.Common;

namespace edificio_digital.Models.Domain.Estructura.TiposEquipo;

/// <summary>Catálogo de tipos de equipamiento (proyector, silla, etc.).</summary>
public class TipoEquipo : IRegistroAuditable
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime? CreadoEn { get; set; }
    public Guid? CreadoPorUsuarioId { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public static string NormalizarNombreComparacion(string nombre) =>
        nombre.Trim().ToUpperInvariant();

    public string? ValidarDatosBasicos()
    {
        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código del tipo de equipo es obligatorio.";

        if (Codigo.Length > 50)
            return "El código no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre del tipo de equipo es obligatorio.";

        if (Nombre.Length > 100)
            return "El nombre no puede superar 100 caracteres.";

        return null;
    }
}
