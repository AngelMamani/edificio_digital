using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Usuarios;

public class AsignarRolesUsuarioRequestDto
{
    [MinLength(1, ErrorMessage = "Debe asignar al menos un rol.")]
    public List<string> Roles { get; set; } = [];
}
