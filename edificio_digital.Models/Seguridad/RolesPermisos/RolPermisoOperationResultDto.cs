namespace edificio_digital.Models.Seguridad.RolesPermisos;

public class RolPermisoOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RolPermisoId { get; set; }
}
