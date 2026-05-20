using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Seguridad.UsuariosRoles;

public class FinalizarUsuarioRolRequestDto
{
    [Display(Name = "Vigencia hasta")]
    [Required(ErrorMessage = "La vigencia hasta es obligatoria.")]
    public DateTime VigenciaHasta { get; set; }
}
