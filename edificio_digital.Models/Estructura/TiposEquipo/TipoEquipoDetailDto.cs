using edificio_digital.Models.Auditoria;

namespace edificio_digital.Models.Estructura.TiposEquipo;

public class TipoEquipoDetailDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public AuditoriaTrazabilidadDto? Trazabilidad { get; set; }
}
