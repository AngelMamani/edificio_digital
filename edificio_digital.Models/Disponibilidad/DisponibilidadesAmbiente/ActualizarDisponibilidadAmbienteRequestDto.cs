using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

public class ActualizarDisponibilidadAmbienteRequestDto
{
    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Franja horaria")]
    [Required(ErrorMessage = "La franja horaria es obligatoria.")]
    public Guid FranjaHorariaId { get; set; }

    [Display(Name = "Vigencia desde")]
    [Required(ErrorMessage = "La vigencia desde es obligatoria.")]
    public DateOnly VigenciaDesde { get; set; }

    [Display(Name = "Vigencia hasta")]
    public DateOnly? VigenciaHasta { get; set; }

    [Display(Name = "Disponible")]
    public bool Disponible { get; set; } = true;
}
