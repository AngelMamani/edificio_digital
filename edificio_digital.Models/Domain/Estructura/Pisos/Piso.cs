using edificio_digital.Models.Domain.Common;

namespace edificio_digital.Models.Domain.Estructura.Pisos;

/// <summary>
/// Piso de un edificio (RF01 — registro de pisos).
/// Tabla DER: <c>pisos</c>. Índice único: (edificio_id, numero).
/// </summary>
public class Piso : IRegistroAuditable
{
    public Guid Id { get; set; }
    public Guid EdificioId { get; set; }
    public int Numero { get; set; }
    public string? Nombre { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime? CreadoEn { get; set; }
    public Guid? CreadoPorUsuarioId { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }

    public static string? NormalizarNombre(string? nombre) =>
        string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim();

    public string? ValidarDatosBasicos()
    {
        if (EdificioId == Guid.Empty)
            return "El edificio es obligatorio.";

        if (Numero < 0)
            return "El número de piso no puede ser negativo.";

        if (Nombre is not null && Nombre.Length > 100)
            return "El nombre del piso no puede superar 100 caracteres.";

        return null;
    }
}
