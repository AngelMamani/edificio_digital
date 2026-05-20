using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Seguridad.UsuariosRoles;

public class CrearUsuarioRolRequestDto
{
    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public Guid UsuarioId { get; set; }

    [Display(Name = "Rol")]
    [Required(ErrorMessage = "El rol es obligatorio.")]
    public Guid RolId { get; set; }

    [Display(Name = "Vigencia desde")]
    [Required(ErrorMessage = "La vigencia desde es obligatoria.")]
    public DateTime VigenciaDesde { get; set; }

    [Display(Name = "Vigencia hasta")]
    public DateTime? VigenciaHasta { get; set; }
}
