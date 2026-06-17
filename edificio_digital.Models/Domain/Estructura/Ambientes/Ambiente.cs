using edificio_digital.Models.Domain.Common;

namespace edificio_digital.Models.Domain.Estructura.Ambientes;

/// <summary>
/// Ambiente físico (RF02, RF04, RF06 — salones, oficinas, aforo, disponibilidad).
/// Tabla DER: <c>ambientes</c>. Índice único: (piso_id, codigo).
/// </summary>
public class Ambiente : IRegistroAuditable
{
    public Guid Id { get; set; }
    public Guid PisoId { get; set; }
    public Guid DependenciaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = AmbienteTipos.Aula;
    public int AforoMaximo { get; set; }
    public string Estado { get; set; } = AmbienteEstados.Activo;
    public bool Publicable { get; set; }
    public string? Observacion { get; set; }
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

    public static string NormalizarEstado(string estado) =>
        estado.Trim().ToUpperInvariant();

    public static string? NormalizarObservacion(string? observacion) =>
        string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();

    public static string? ValidarEstadoValor(string estado) =>
        AmbienteEstados.EsValido(estado) ? null : $"El estado '{estado}' no es válido.";

    public bool EstaDisponibleParaUso =>
        Estado == AmbienteEstados.Activo;

    public string? ValidarDatosBasicos()
    {
        if (PisoId == Guid.Empty)
            return "El piso es obligatorio.";

        if (DependenciaId == Guid.Empty)
            return "La dependencia es obligatoria.";

        if (string.IsNullOrWhiteSpace(Codigo))
            return "El código del ambiente es obligatorio.";

        if (Codigo.Length > 50)
            return "El código no puede superar 50 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre del ambiente es obligatorio.";

        if (Nombre.Length > 150)
            return "El nombre no puede superar 150 caracteres.";

        if (string.IsNullOrWhiteSpace(Tipo))
            return "El tipo de ambiente es obligatorio.";

        if (Tipo.Length > 50)
            return "El tipo no puede superar 50 caracteres.";

        if (AforoMaximo <= 0)
            return "El aforo máximo debe ser mayor que cero.";

        if (string.IsNullOrWhiteSpace(Estado))
            return "El estado del ambiente es obligatorio.";

        if (!AmbienteEstados.EsValido(Estado))
            return "El estado del ambiente no es válido.";

        if (Observacion is not null && Observacion.Length > 500)
            return "La observación no puede superar 500 caracteres.";

        return null;
    }
}
