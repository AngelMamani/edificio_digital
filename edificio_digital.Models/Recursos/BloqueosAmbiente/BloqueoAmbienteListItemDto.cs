namespace edificio_digital.Models.Recursos.BloqueosAmbiente;

public class BloqueoAmbienteListItemDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid BloqueadoPorUsuarioId { get; set; }
    public string MotivoBloqueo { get; set; } = string.Empty;
    public DateTime BloqueadoEn { get; set; }
    public Guid? DesbloqueadoPorUsuarioId { get; set; }
    public string? MotivoDesbloqueo { get; set; }
    public DateTime? DesbloqueadoEn { get; set; }
    public bool Activo { get; set; }
}
