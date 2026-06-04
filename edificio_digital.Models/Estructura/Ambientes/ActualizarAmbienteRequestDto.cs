using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Estructura.Ambientes;

namespace edificio_digital.Models.Estructura.Ambientes;

public class ActualizarAmbienteRequestDto
{
    [Display(Name = "Piso")]
    [Required(ErrorMessage = "El piso es obligatorio.")]
    public Guid PisoId { get; set; }

    [Display(Name = "Dependencia")]
    [Required(ErrorMessage = "La dependencia es obligatoria.")]
    public Guid DependenciaId { get; set; }

    [Display(Name = "Código")]
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Tipo { get; set; } = AmbienteTipos.Aula;

    [Display(Name = "Aforo máximo")]
    [Required(ErrorMessage = "El aforo es obligatorio.")]
    [Range(1, 10000, ErrorMessage = "El aforo debe estar entre 1 y 10000.")]
    public int AforoMaximo { get; set; }

    [Display(Name = "Estado")]
    [MaxLength(50)]
    public string Estado { get; set; } = AmbienteEstados.Activo;

    [Display(Name = "Visible en consulta pública")]
    public bool Publicable { get; set; }

    [Display(Name = "Observación")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Observacion { get; set; }

    public List<AmbienteEquipamientoLineaRequestDto> Equipamiento { get; set; } = [];
}
