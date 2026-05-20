using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Recursos.HistorialUsoEquipo;

public class RegistrarInicioUsoEquipoRequestDto
{
    [Display(Name = "Equipo")]
    [Required(ErrorMessage = "El equipo es obligatorio.")]
    public Guid EquipoId { get; set; }

    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Usuario")]
    public Guid? UsuarioId { get; set; }

    [Display(Name = "Motivo")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string? Motivo { get; set; }
}
