namespace edificio_digital.Models.Auditoria.HistorialLogin;

public class HistorialLoginDetailDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string UsuarioIntentado { get; set; } = string.Empty;
    public bool Exitoso { get; set; }
    public string? Causa { get; set; }
    public string? DetalleError { get; set; }
    public string? DireccionIp { get; set; }
    public string? AgenteUsuario { get; set; }
}
