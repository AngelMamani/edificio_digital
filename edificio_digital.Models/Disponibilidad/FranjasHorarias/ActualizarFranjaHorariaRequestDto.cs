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
    [RegularExpression(FranjaHorariaHoras.PatronHora, ErrorMessage = "Use formato HH:mm (ej. 08:00).")]
    public string HoraInicio { get; set; } = "08:00";

    [Display(Name = "Hora fin")]
    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    [RegularExpression(FranjaHorariaHoras.PatronHora, ErrorMessage = "Use formato HH:mm (ej. 19:00).")]
    public string HoraFin { get; set; } = "19:00";
}
