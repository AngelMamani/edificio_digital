using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Reservas.PrioridadesReserva;

public class ActualizarPrioridadReservaRequestDto
{
    [Display(Name = "Rol")]
    public Guid? RolId { get; set; }

    [Display(Name = "Tipo de usuario")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string? TipoUsuario { get; set; }

    [Display(Name = "Nivel de prioridad")]
    [Required(ErrorMessage = "El nivel de prioridad es obligatorio.")]
    [Range(1, 1000, ErrorMessage = "El nivel debe ser mayor que cero.")]
    public int NivelPrioridad { get; set; }

    [Display(Name = "Antelación (horas)")]
    [Range(0, 8760, ErrorMessage = "La antelación no puede ser negativa.")]
    public int AntelacionHoras { get; set; }

    public bool Activo { get; set; } = true;
}
