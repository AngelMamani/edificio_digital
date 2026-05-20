using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Reservas.Reservas;

namespace edificio_digital.Models.Reservas.Reservas;

public class CambiarEstadoReservaRequestDto
{
    [Display(Name = "Estado")]
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [MaxLength(50)]
    public string Estado { get; set; } = ReservaEstados.Pendiente;
}
