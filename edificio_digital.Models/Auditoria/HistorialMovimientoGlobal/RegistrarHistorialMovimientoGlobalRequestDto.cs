using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Models.Auditoria.HistorialMovimientoGlobal;

public class RegistrarHistorialMovimientoGlobalRequestDto
{
    [Display(Name = "Entidad")]
    [Required(ErrorMessage = "La entidad es obligatoria.")]
    [MaxLength(100)]
    public string Entidad { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? EntidadId { get; set; }

    [Display(Name = "Acción")]
    [Required(ErrorMessage = "La acción es obligatoria.")]
    [MaxLength(50)]
    public string Accion { get; set; } = AuditoriaAcciones.Actualizar;

    [MaxLength(150)]
    public string? CreadoPor { get; set; }

    [MaxLength(150)]
    public string? ModificadoPor { get; set; }

    [MaxLength(150)]
    public string? EliminadoPor { get; set; }

    [MaxLength(250)]
    public string? Motivo { get; set; }

    public string? DetalleJson { get; set; }
}
