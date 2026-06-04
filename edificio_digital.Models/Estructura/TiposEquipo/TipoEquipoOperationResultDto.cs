namespace edificio_digital.Models.Estructura.TiposEquipo;

public class TipoEquipoOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? TipoEquipoId { get; set; }
}
