using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Estructura.Pisos;

public class ActualizarPisoRequestDto
{
    [Display(Name = "Edificio")]
    [Required(ErrorMessage = "El edificio es obligatorio.")]
    public Guid EdificioId { get; set; }

    [Display(Name = "Número de piso")]
    [Required(ErrorMessage = "El número de piso es obligatorio.")]
    [Range(0, 200, ErrorMessage = "El número debe estar entre 0 y 200.")]
    public int Numero { get; set; }

    [Display(Name = "Nombre")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string? Nombre { get; set; }

    public bool Activo { get; set; } = true;
}
