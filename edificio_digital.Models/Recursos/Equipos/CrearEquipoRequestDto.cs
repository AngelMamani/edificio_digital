using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Recursos.Equipos;

namespace edificio_digital.Models.Recursos.Equipos;

// Datos de entrada para alta de equipo (validación de UI/API).
public class CrearEquipoRequestDto
{
    [Display(Name = "Ambiente")]
    [Required(ErrorMessage = "El ambiente es obligatorio.")]
    public Guid AmbienteId { get; set; }

    [Display(Name = "Dependencia")]
    [Required(ErrorMessage = "La dependencia es obligatoria.")]
    public Guid DependenciaId { get; set; }

    [Display(Name = "Código patrimonial")]
    [Required(ErrorMessage = "El código patrimonial es obligatorio.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string CodigoPatrimonial { get; set; } = string.Empty;

    [Display(Name = "Serie")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string? Serie { get; set; }

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Tipo { get; set; } = EquipoTipos.Proyeccion;

    [Display(Name = "Estado")]
    [MaxLength(50)]
    public string Estado { get; set; } = EquipoEstados.Operativo;
}
