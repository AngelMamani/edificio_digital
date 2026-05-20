namespace edificio_digital.Models.Estructura.Ambientes;

public class AmbienteOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? AmbienteId { get; set; }
}
