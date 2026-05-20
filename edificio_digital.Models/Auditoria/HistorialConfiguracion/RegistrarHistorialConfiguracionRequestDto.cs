using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Models.Auditoria.HistorialConfiguracion;

public class RegistrarHistorialConfiguracionRequestDto
{
    [Display(Name = "Módulo")]
    [Required(ErrorMessage = "El módulo es obligatorio.")]
    [MaxLength(100)]
    public string Modulo { get; set; } = string.Empty;

    [Display(Name = "Clave")]
    [Required(ErrorMessage = "La clave es obligatoria.")]
    [MaxLength(150)]
    public string ClaveConfiguracion { get; set; } = string.Empty;

    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }

    [Display(Name = "Acción")]
    [Required(ErrorMessage = "La acción es obligatoria.")]
    [MaxLength(50)]
    public string Accion { get; set; } = AuditoriaAcciones.Actualizar;

    [MaxLength(150)]
    public string? EjecutadoPor { get; set; }

    [MaxLength(500)]
    public string? Observacion { get; set; }
}
