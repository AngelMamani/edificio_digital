namespace edificio_digital.Models.Auditoria;

public class AuditoriaCatalogoCambioDto
{
    public string Entidad { get; set; } = string.Empty;
    public Guid RegistroId { get; set; }
    public string RegistroNombre { get; set; } = string.Empty;
    public string? RegistroCodigo { get; set; }
    public DateTime? CreadoEn { get; set; }
    public string? CreadoPorNombre { get; set; }
    public DateTime? ModificadoEn { get; set; }
    public string? ModificadoPorNombre { get; set; }
}
