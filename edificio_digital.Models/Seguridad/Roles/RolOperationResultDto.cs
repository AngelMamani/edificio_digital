namespace edificio_digital.Models.Seguridad.Roles;

public class RolOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RolId { get; set; }
}
