namespace edificio_digital.Models.Auditoria.HistorialMovimientoGlobal;

public class HistorialMovimientoGlobalListItemDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Entidad { get; set; } = string.Empty;
    public string? EntidadId { get; set; }
    public string Accion { get; set; } = string.Empty;
}
