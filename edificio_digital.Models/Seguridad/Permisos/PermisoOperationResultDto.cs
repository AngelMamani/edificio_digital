namespace edificio_digital.Models.Seguridad.Permisos;

public class PermisoOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? PermisoId { get; set; }
}
