using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Estructura.Edificios;

public class ActualizarEdificioRequestDto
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

    [Display(Name = "Total de pisos")]
    [Range(1, 100, ErrorMessage = "Indique entre 1 y 100 pisos.")]
    public int TotalPisos { get; set; } = 1;

    public bool Activo { get; set; } = true;
}
