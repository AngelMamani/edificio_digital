using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Estructura.Dependencias;

namespace edificio_digital.Models.Estructura.Dependencias;

public class ActualizarDependenciaRequestDto
{
    [Display(Name = "Sede")]
    [Required(ErrorMessage = "La sede es obligatoria.")]
    public Guid SedeId { get; set; }

    [Display(Name = "Código")]
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Tipo { get; set; } = DependenciaTipos.AreaAdministrativa;

    public bool Activo { get; set; } = true;
}
