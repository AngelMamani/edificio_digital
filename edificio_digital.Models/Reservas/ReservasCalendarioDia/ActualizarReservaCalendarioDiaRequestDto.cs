using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Reservas.Reservas;

namespace edificio_digital.Models.Reservas.ReservasCalendarioDia;

public class ActualizarReservaCalendarioDiaRequestDto
{
    [Display(Name = "Fecha")]
    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateOnly Fecha { get; set; }

    [Display(Name = "Hora inicio")]
    [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
    public TimeOnly HoraInicio { get; set; }

    [Display(Name = "Hora fin")]
    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    public TimeOnly HoraFin { get; set; }

    [Display(Name = "Estado")]
    [MaxLength(50)]
    public string Estado { get; set; } = ReservaEstados.Pendiente;
}
