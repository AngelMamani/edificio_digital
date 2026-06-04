namespace edificio_digital.Models.Estructura.TiposEquipo;

public class TipoEquipoListItemDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool TieneAmbientes { get; set; }
}
