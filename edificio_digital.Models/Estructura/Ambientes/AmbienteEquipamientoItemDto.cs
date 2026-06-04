namespace edificio_digital.Models.Estructura.Ambientes;

public class AmbienteEquipamientoItemDto
{
    public Guid TipoEquipoId { get; set; }
    public string TipoEquipoCodigo { get; set; } = string.Empty;
    public string TipoEquipoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}
