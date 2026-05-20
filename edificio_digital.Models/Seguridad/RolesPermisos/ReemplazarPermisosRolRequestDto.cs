using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Seguridad.RolesPermisos;

public class ReemplazarPermisosRolRequestDto
{
    [MinLength(0, ErrorMessage = "La lista de permisos no puede ser nula.")]
    public List<Guid> PermisoIds { get; set; } = [];
}
