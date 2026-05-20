using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Estructura.Sedes;

public class ActualizarSedeRequestDto
{
    [Display(Name = "Código")]
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Dirección")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;
}
