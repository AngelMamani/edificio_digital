namespace edificio_digital.Models.Domain.Auth;

public class UserCredential
{
    public Guid Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string? TipoUsuario { get; set; }
    public bool Activo { get; set; } = true;
    public Guid? DependenciaId { get; set; }
    public string Contrasena { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}
