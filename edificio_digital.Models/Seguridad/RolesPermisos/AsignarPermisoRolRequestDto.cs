using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Seguridad.RolesPermisos;

public class AsignarPermisoRolRequestDto
{
    [Display(Name = "Rol")]
    [Required(ErrorMessage = "El rol es obligatorio.")]
    public Guid RolId { get; set; }

    [Display(Name = "Permiso")]
    [Required(ErrorMessage = "El permiso es obligatorio.")]
    public Guid PermisoId { get; set; }
}
