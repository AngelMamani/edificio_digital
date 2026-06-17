using edificio_digital.Models.Domain.Common;

namespace edificio_digital.Models.Domain.Estructura.Edificios;

/// <summary>
/// Edificio dentro de una sede (RF01 — infraestructura física).
/// Tabla DER: <c>edificios</c>. Índice único: (sede_id, codigo).
/// </summary>
public class Edificio : IRegistroAuditable
{
    public Guid Id { get; set; }
    public Guid SedeId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Cantidad de pisos del edificio (1 = planta baja única). Al guardar se generan pisos 1..N.</summary>
    public int TotalPisos { get; set; } = 1;

    public bool Activo { get; set; } = true;
    public DateTime? CreadoEn { get; set; }
    public Guid? CreadoPorUsuarioId { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }

    public const int TotalPisosMinimo = 1;
    public const int TotalPisosMaximo = 100;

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

        if (TotalPisos < TotalPisosMinimo || TotalPisos > TotalPisosMaximo)
            return $"El total de pisos debe estar entre {TotalPisosMinimo} y {TotalPisosMaximo}.";

        return null;
    }
}
