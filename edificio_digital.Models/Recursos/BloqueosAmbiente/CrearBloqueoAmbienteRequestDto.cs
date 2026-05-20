using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Recursos.BloqueosAmbiente;

public class CrearBloqueoAmbienteRequestDto
{
    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Motivo del bloqueo")]
    [Required(ErrorMessage = "El motivo del bloqueo es obligatorio.")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string MotivoBloqueo { get; set; } = string.Empty;
}
