namespace edificio_digital.Models.Auditoria;

// Metadatos HTTP del actor al registrar un evento de auditoría desde la API.
public class AuditoriaRegistroContexto
{
    public Guid? ActorUsuarioId { get; init; }
    public string? DireccionIp { get; init; }
    public string? AgenteUsuario { get; init; }
}
