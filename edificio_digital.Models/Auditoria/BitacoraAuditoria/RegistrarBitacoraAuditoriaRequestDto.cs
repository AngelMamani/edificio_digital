using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Auditoria;

namespace edificio_digital.Models.Auditoria.BitacoraAuditoria;

public class RegistrarBitacoraAuditoriaRequestDto
{
    [Display(Name = "Tabla")]
    [Required(ErrorMessage = "La tabla es obligatoria.")]
    [MaxLength(100)]
    public string Tabla { get; set; } = string.Empty;

    [Display(Name = "Registro")]
    [Required(ErrorMessage = "El identificador del registro es obligatorio.")]
    [MaxLength(100)]
    public string RegistroId { get; set; } = string.Empty;

    [Display(Name = "Acción")]
    [Required(ErrorMessage = "La acción es obligatoria.")]
    [MaxLength(50)]
    public string Accion { get; set; } = AuditoriaAcciones.Actualizar;

    public string? ValoresAnterioresJson { get; set; }
    public string? ValoresNuevosJson { get; set; }

    [MaxLength(50)]
    public string? DireccionIp { get; set; }

    [MaxLength(250)]
    public string? AgenteUsuario { get; set; }

    public Guid? ActorUsuarioId { get; set; }
}
