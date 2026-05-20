namespace edificio_digital.Models.Usuarios;

/// <summary>
/// Detalle para edición/visualización admin. Sin contraseña (RNF01).
/// </summary>
public class UsuarioDetailDto
{
    public Guid Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public Guid? DependenciaId { get; set; }
    public List<string> Roles { get; set; } = [];
}
