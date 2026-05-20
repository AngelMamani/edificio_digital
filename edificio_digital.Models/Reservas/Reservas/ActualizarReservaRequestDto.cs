using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Reservas.Reservas;

namespace edificio_digital.Models.Reservas.Reservas;

public class ActualizarReservaRequestDto
{
    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Dependencia solicitante")]
    public Guid? DependenciaSolicitanteId { get; set; }

    [Display(Name = "Tipo de reserva")]
    [Required(ErrorMessage = "El tipo de reserva es obligatorio.")]
    [MaxLength(50)]
    public string TipoReserva { get; set; } = ReservaTipos.Puntual;

    [Display(Name = "Fecha inicio")]
    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly FechaInicio { get; set; }

    [Display(Name = "Fecha fin")]
    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    public DateOnly FechaFin { get; set; }

    [Display(Name = "Hora inicio")]
    public TimeOnly? HoraInicio { get; set; }

    [Display(Name = "Hora fin")]
    public TimeOnly? HoraFin { get; set; }

    [Display(Name = "Tipo de franja")]
    [Required(ErrorMessage = "El tipo de franja es obligatorio.")]
    [MaxLength(50)]
    public string TipoFranja { get; set; } = ReservaTiposFranja.HorarioEspecifico;

    [Display(Name = "Regla de recurrencia")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string? ReglaRecurrencia { get; set; }

    [Display(Name = "Motivo")]
    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}
