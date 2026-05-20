namespace edificio_digital.Models.Reservas.HistorialUsoAmbiente;

public class HistorialUsoAmbienteListItemDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid? UsuarioId { get; set; }
    public Guid? ReservaId { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime? Fin { get; set; }
    public string TipoUso { get; set; } = string.Empty;
    public string? Observacion { get; set; }
}
