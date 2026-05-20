namespace edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;

// Bloqueo operativo de un ambiente con trazabilidad de quién bloquea/desbloquea (RF06/RF12).
public class BloqueoAmbiente
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid BloqueadoPorUsuarioId { get; set; }
    public string MotivoBloqueo { get; set; } = string.Empty;
    public DateTime BloqueadoEn { get; set; }
    public Guid? DesbloqueadoPorUsuarioId { get; set; }
    public string? MotivoDesbloqueo { get; set; }
    public DateTime? DesbloqueadoEn { get; set; }
    public bool Activo { get; set; } = true;

    public static string NormalizarMotivo(string motivo) =>
        motivo.Trim();

    // Indica si el bloqueo sigue vigente.
    public bool EstaVigente =>
        Activo && DesbloqueadoEn is null;

    // Reglas al crear un bloqueo nuevo.
    public string? ValidarRegistroBloqueo()
    {
        if (AmbienteId == Guid.Empty)
            return "El ambiente es obligatorio.";

        if (BloqueadoPorUsuarioId == Guid.Empty)
            return "El usuario que bloquea es obligatorio.";

        if (string.IsNullOrWhiteSpace(MotivoBloqueo))
            return "El motivo del bloqueo es obligatorio.";

        if (MotivoBloqueo.Length > 250)
            return "El motivo del bloqueo no puede superar 250 caracteres.";

        if (BloqueadoEn == default)
            return "La fecha de bloqueo es obligatoria.";

        return null;
    }

    // Reglas al cerrar un bloqueo activo.
    public string? ValidarDesbloqueo(Guid desbloqueadoPorUsuarioId, string motivoDesbloqueo, DateTime desbloqueadoEn)
    {
        if (!Activo || DesbloqueadoEn is not null)
            return "El bloqueo ya no está activo.";

        if (desbloqueadoPorUsuarioId == Guid.Empty)
            return "El usuario que desbloquea es obligatorio.";

        if (string.IsNullOrWhiteSpace(motivoDesbloqueo))
            return "El motivo del desbloqueo es obligatorio.";

        if (motivoDesbloqueo.Length > 250)
            return "El motivo del desbloqueo no puede superar 250 caracteres.";

        if (desbloqueadoEn == default)
            return "La fecha de desbloqueo es obligatoria.";

        if (desbloqueadoEn < BloqueadoEn)
            return "La fecha de desbloqueo no puede ser anterior al bloqueo.";

        return null;
    }
}
