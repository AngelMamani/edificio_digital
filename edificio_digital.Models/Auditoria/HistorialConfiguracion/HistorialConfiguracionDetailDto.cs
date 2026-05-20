namespace edificio_digital.Models.Auditoria.HistorialConfiguracion;

public class HistorialConfiguracionDetailDto
{
    public Guid Id { get; set; }
    public DateTime FechaHora { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public string ClaveConfiguracion { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? EjecutadoPor { get; set; }
    public string? Observacion { get; set; }
}
