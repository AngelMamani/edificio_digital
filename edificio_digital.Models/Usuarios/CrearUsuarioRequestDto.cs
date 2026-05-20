using System.ComponentModel.DataAnnotations;
using edificio_digital.Models.Domain.Usuarios;

namespace edificio_digital.Models.Usuarios;

public class CrearUsuarioRequestDto
{
    [Display(Name = "Nombre de usuario")]
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres.")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    [MaxLength(50)]
    public string Tipo { get; set; } = UsuarioTipos.Usuario;

    public Guid? DependenciaId { get; set; }

    [MinLength(1, ErrorMessage = "Debe asignar al menos un rol.")]
    public List<string> Roles { get; set; } = [];
}
