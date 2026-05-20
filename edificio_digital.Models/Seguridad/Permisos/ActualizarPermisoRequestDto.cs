using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Seguridad.Permisos;

public class ActualizarPermisoRequestDto
{
    [Display(Name = "Código")]
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Display(Name = "Recurso")]
    [Required(ErrorMessage = "El recurso es obligatorio.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Recurso { get; set; } = string.Empty;

    [Display(Name = "Acción")]
    [Required(ErrorMessage = "La acción es obligatoria.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Accion { get; set; } = string.Empty;
}
