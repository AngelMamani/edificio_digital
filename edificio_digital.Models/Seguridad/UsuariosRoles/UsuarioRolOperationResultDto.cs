namespace edificio_digital.Models.Seguridad.UsuariosRoles;

public class UsuarioRolOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? UsuarioRolId { get; set; }
}
