namespace edificio_digital.Models.Auditoria.BitacoraAuditoria;

public class BitacoraAuditoriaListItemDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Tabla { get; set; } = string.Empty;
    public string RegistroId { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public Guid? ActorUsuarioId { get; set; }
    public string? ActorNombre { get; set; }
}
