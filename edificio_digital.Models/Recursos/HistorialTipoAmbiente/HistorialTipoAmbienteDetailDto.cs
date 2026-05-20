namespace edificio_digital.Models.Recursos.HistorialTipoAmbiente;

public class HistorialTipoAmbienteDetailDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public string TipoAnterior { get; set; } = string.Empty;
    public string TipoNuevo { get; set; } = string.Empty;
    public string MotivoCambio { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; }
}
