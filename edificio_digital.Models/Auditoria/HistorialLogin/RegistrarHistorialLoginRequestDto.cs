using System.ComponentModel.DataAnnotations;

namespace edificio_digital.Models.Auditoria.HistorialLogin;

public class RegistrarHistorialLoginRequestDto
{
    [Display(Name = "Usuario intentado")]
    [Required(ErrorMessage = "El usuario intentado es obligatorio.")]
    [MaxLength(200)]
    public string UsuarioIntentado { get; set; } = string.Empty;

    public bool Exitoso { get; set; }

    [MaxLength(250)]
    public string? Causa { get; set; }

    public string? DetalleError { get; set; }

    [MaxLength(50)]
    public string? DireccionIp { get; set; }

    [MaxLength(250)]
    public string? AgenteUsuario { get; set; }
}
