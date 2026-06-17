using edificio_digital.Models.Domain.Common;

namespace edificio_digital.Models.Domain.Estructura.Dependencias;

/// <summary>
/// Dependencia institucional por sede (RF05 — asignación de ambientes).
/// Tabla DER: <c>dependencias</c>. Índice único: (sede_id, codigo).
/// </summary>
public class Dependencia : IRegistroAuditable
{
    public Guid Id { get; set; }
    public Guid SedeId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = DependenciaTipos.AreaAdministrativa;
    public bool Activo { get; set; } = true;
    public DateTime? CreadoEn { get; set; }
    public Guid? CreadoPorUsuarioId { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }

    public static string NormalizarCodigo(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public static string NormalizarTipo(string tipo) =>
        tipo.Trim().ToUpperInvariant();

    public string? ValidarDatosBasicos()
    {
        if (SedeId == Guid.Empty)
            return "La sede es obligatoria.";

        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código de la dependencia es obligatorio.";

        if (Codigo.Length > 50)
            return "El código no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre de la dependencia es obligatorio.";

        if (Nombre.Length > 150)
            return "El nombre no puede superar 150 caracteres.";

        if (string.IsNullOrWhiteSpace(Tipo))
            return "El tipo de dependencia es obligatorio.";

        if (Tipo.Length > 50)
            return "El tipo no puede superar 50 caracteres.";

        if (!DependenciaTipos.EsValido(Tipo))
            return $"El tipo '{Tipo}' no es válido. Use {DependenciaTipos.Facultad} o {DependenciaTipos.AreaAdministrativa}.";

        return null;
    }
}
