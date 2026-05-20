using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Models.Disponibilidad.FranjasHorarias;

public class ActualizarFranjaHorariaRequestDto
{
    [Display(Name = "Día de la semana")]
    [Required(ErrorMessage = "El día de la semana es obligatorio.")]
    [Range(FranjaHorariaDiasSemana.Minimo, FranjaHorariaDiasSemana.Maximo,
        ErrorMessage = "El día debe estar entre 1 (lunes) y 7 (domingo).")]
    public int DiaSemana { get; set; }

    [Display(Name = "Hora inicio")]
    [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
    public TimeOnly HoraInicio { get; set; }

    [Display(Name = "Hora fin")]
    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    public TimeOnly HoraFin { get; set; }
}
