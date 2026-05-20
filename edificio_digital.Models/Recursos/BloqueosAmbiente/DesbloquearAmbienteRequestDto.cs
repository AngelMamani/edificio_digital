using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Recursos.BloqueosAmbiente;

public class DesbloquearAmbienteRequestDto
{
    [Display(Name = "Motivo del desbloqueo")]
    [Required(ErrorMessage = "El motivo del desbloqueo es obligatorio.")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string MotivoDesbloqueo { get; set; } = string.Empty;
}
