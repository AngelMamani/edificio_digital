namespace edificio_digital.Models.Recursos.HistorialUsoEquipo;

public class HistorialUsoEquipoListItemDto
{
    public Guid Id { get; set; }
    public Guid EquipoId { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid? UsuarioId { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime? Fin { get; set; }
    public string? Motivo { get; set; }
}
