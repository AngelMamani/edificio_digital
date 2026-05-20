using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Seguridad.UsuariosRoles;

public class ActualizarUsuarioRolRequestDto
{
    [Display(Name = "Vigencia desde")]
    [Required(ErrorMessage = "La vigencia desde es obligatoria.")]
    public DateTime VigenciaDesde { get; set; }

    [Display(Name = "Vigencia hasta")]
    public DateTime? VigenciaHasta { get; set; }
}
