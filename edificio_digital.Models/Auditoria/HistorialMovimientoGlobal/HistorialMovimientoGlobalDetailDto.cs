namespace edificio_digital.Models.Auditoria.HistorialMovimientoGlobal;

public class HistorialMovimientoGlobalDetailDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Entidad { get; set; } = string.Empty;
    public string? EntidadId { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? CreadoPor { get; set; }
    public string? ModificadoPor { get; set; }
    public string? EliminadoPor { get; set; }
    public string? Motivo { get; set; }
    public string? DetalleJson { get; set; }
}
