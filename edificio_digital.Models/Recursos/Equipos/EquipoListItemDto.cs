namespace edificio_digital.Models.Recursos.Equipos;

// Fila de listado de equipos para tablas de administración.
public class EquipoListItemDto
{
    public Guid Id { get; set; }
    public Guid AmbienteId { get; set; }
    public Guid DependenciaId { get; set; }
    public string CodigoPatrimonial { get; set; } = string.Empty;
    public string? Serie { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}
