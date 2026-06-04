namespace edificio_digital.Models.Estructura.TiposAmbiente;

public class TipoAmbienteListItemDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool TieneAmbientes { get; set; }
}
