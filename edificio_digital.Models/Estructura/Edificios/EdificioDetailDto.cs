using edificio_digital.Models.Auditoria;

namespace edificio_digital.Models.Estructura.Edificios;

public class EdificioDetailDto
{
    public Guid Id { get; set; }
    public Guid SedeId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int TotalPisos { get; set; }
    public bool Activo { get; set; }
    public AuditoriaTrazabilidadDto? Trazabilidad { get; set; }
}
