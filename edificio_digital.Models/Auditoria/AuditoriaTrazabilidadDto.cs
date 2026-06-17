namespace edificio_digital.Models.Auditoria;

public class AuditoriaTrazabilidadDto
{
    public DateTime? CreadoEn { get; set; }
    public Guid? CreadoPorUsuarioId { get; set; }
    public string? CreadoPorNombre { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public Guid? ModificadoPorUsuarioId { get; set; }
    public string? ModificadoPorNombre { get; set; }
}
