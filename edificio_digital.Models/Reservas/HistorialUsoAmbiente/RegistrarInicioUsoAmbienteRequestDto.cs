using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Reservas.HistorialUsoAmbiente;

namespace edificio_digital.Models.Reservas.HistorialUsoAmbiente;

public class RegistrarInicioUsoAmbienteRequestDto
{
    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Usuario")]
    public Guid? UsuarioId { get; set; }

    [Display(Name = "Reserva")]
    public Guid? ReservaId { get; set; }

    [Display(Name = "Tipo de uso")]
    [Required(ErrorMessage = "El tipo de uso es obligatorio.")]
    [MaxLength(50)]
    public string TipoUso { get; set; } = HistorialUsoAmbienteTipos.Reserva;

    [Display(Name = "Observación")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Observacion { get; set; }
}
