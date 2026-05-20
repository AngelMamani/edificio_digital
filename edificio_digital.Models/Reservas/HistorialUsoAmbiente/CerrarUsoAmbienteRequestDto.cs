using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Reservas.HistorialUsoAmbiente;

public class CerrarUsoAmbienteRequestDto
{
    [Display(Name = "Observación")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Observacion { get; set; }
}
