using edificio_digital.Models.Auditoria;

namespace edificio_digital.Models.Estructura.Ambientes;

public class AmbienteDetailDto
{
    public Guid Id { get; set; }
    public Guid PisoId { get; set; }
    public int PisoNumero { get; set; }
    public string EdificioEtiqueta { get; set; } = string.Empty;
    public Guid DependenciaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int AforoMaximo { get; set; }
    public string Estado { get; set; } = string.Empty;
    public bool Publicable { get; set; }
    public string? Observacion { get; set; }
    public List<AmbienteEquipamientoItemDto> Equipamiento { get; set; } = [];
    public AuditoriaTrazabilidadDto? Trazabilidad { get; set; }
}
