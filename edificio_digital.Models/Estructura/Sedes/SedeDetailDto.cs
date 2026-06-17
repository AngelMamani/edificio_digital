using edificio_digital.Models.Auditoria;

namespace edificio_digital.Models.Estructura.Sedes;

public class SedeDetailDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public bool Activo { get; set; }
    public AuditoriaTrazabilidadDto? Trazabilidad { get; set; }
}
