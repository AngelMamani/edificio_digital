namespace edificio_digital.Models.Auditoria.HistorialConfiguracion;

public class HistorialConfiguracionListItemDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public string ClaveConfiguracion { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? EjecutadoPor { get; set; }
}
