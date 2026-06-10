using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Usuarios;

public class ActualizarUsuarioRequestDto
{
    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Nombre completo")]
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public Guid? DependenciaId { get; set; }

    public List<string> Roles { get; set; } = [];
}
