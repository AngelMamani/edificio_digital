namespace edificio_digital.Models.Auditoria.HistorialLogin;

public class HistorialLoginListItemDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string UsuarioIntentado { get; set; } = string.Empty;
    public bool Exitoso { get; set; }
    public string? Causa { get; set; }
}
