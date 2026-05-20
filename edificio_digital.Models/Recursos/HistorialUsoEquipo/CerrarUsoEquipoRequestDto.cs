using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Recursos.HistorialUsoEquipo;

public class CerrarUsoEquipoRequestDto
{
    [Display(Name = "Motivo")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string? Motivo { get; set; }
}
