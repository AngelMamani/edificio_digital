using edificio_digital.Models.Auditoria;

namespace edificio_digital.Models.Estructura.Pisos;

public class PisoDetailDto
{
    public Guid Id { get; set; }
    public Guid EdificioId { get; set; }
    public int Numero { get; set; }
    public string? Nombre { get; set; }
    public bool Activo { get; set; }
    public AuditoriaTrazabilidadDto? Trazabilidad { get; set; }
}
