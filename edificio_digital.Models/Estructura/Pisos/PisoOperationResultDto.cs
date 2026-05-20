namespace edificio_digital.Models.Estructura.Pisos;

public class PisoOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? PisoId { get; set; }
}
