using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Recursos.HistorialTipoAmbiente;

public class RegistrarCambioTipoAmbienteRequestDto
{
    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Tipo anterior")]
    [Required(ErrorMessage = "El tipo anterior es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string TipoAnterior { get; set; } = string.Empty;

    [Display(Name = "Tipo nuevo")]
    [Required(ErrorMessage = "El tipo nuevo es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string TipoNuevo { get; set; } = string.Empty;

    [Display(Name = "Motivo del cambio")]
    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string MotivoCambio { get; set; } = string.Empty;
}
