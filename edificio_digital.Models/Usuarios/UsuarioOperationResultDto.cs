namespace edificio_digital.Models.Usuarios;

/// <summary>
/// Respuesta estándar de casos de uso de usuarios (Application la devolverá al Host).
/// </summary>
public class UsuarioOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? UsuarioId { get; set; }
}
