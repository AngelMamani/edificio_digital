namespace edificio_digital.Models.Domain.Recursos.Equipos;

// Equipo patrimonial asignado a un ambiente y dependencia (RF03). Tabla DER: recursos.equipos.
public class Equipo
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid DependenciaId { get; set; }
    public string CodigoPatrimonial { get; set; } = string.Empty;
    public string? Serie { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = EquipoTipos.Proyeccion;
    public string Estado { get; set; } = EquipoEstados.Operativo;

    // Código patrimonial único en todo el sistema (mayúsculas).
    public static string NormalizarCodigoPatrimonial(string codigo) =>
        codigo.Trim().ToUpperInvariant();

    public static string NormalizarNombre(string nombre) =>
        nombre.Trim();

    public static string NormalizarTipo(string tipo) =>
        tipo.Trim().ToUpperInvariant();

    public static string NormalizarEstado(string estado) =>
        estado.Trim().ToUpperInvariant();

    public static string? NormalizarSerie(string? serie) =>
        string.IsNullOrWhiteSpace(serie) ? null : serie.Trim();

    // Valida un estado sin construir la entidad completa (p. ej. SetEstado).
    public static string? ValidarEstadoValor(string estado) =>
        EquipoEstados.EsValido(estado) ? null : $"El estado '{estado}' no es válido.";

    // Indica si el equipo puede usarse en operaciones normales.
    public bool EstaOperativo =>
        Estado == EquipoEstados.Operativo;

    // Reglas de dominio estables antes de persistir (Application puede invocar esto).
    public string? ValidarDatosBasicos()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (DependenciaId == Guid.Empty)
            return "La dependencia es obligatoria.";

        if (string.IsNullOrWhiteSpace(CodigoPatrimonial))
            return "El código patrimonial es obligatorio.";

        if (CodigoPatrimonial.Length > 100)
            return "El código patrimonial no puede superar 100 caracteres.";

        if (Serie is not null && Serie.Length > 100)
            return "La serie no puede superar 100 caracteres.";

        if (string.IsNullOrWhiteSpace(Nombre))
            return "El nombre del equipo es obligatorio.";

        if (Nombre.Length > 150)
            return "El nombre no puede superar 150 caracteres.";

        if (string.IsNullOrWhiteSpace(Tipo))
            return "El tipo de equipo es obligatorio.";

        if (Tipo.Length > 50)
            return "El tipo no puede superar 50 caracteres.";

        if (!EquipoTipos.EsValido(Tipo))
            return $"El tipo '{Tipo}' no es válido.";

        if (string.IsNullOrWhiteSpace(Estado))
            return "El estado del equipo es obligatorio.";

        if (Estado.Length > 50)
            return "El estado no puede superar 50 caracteres.";

        if (!EquipoEstados.EsValido(Estado))
            return "El estado del equipo no es válido.";

        return null;
    }
}
