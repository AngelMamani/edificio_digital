namespace edificio_digital.Models.Domain.Seguridad.RolesPermisos;

// Asignación de un permiso a un rol (tabla puente). Tabla BD: seguridad.roles_permisos.
public class RolPermiso
{
    public Guid Id { get; set; }
    public Guid RolId { get; set; }
    public Guid PermisoId { get; set; }

    public string? ValidarAsignacion()
    {
        if (RolId == Guid.Empty)
            return "El rol es obligatorio.";

        if (PermisoId == Guid.Empty)
            return "El permiso es obligatorio.";

        return null;
    }
}
