namespace edificio_digital.Models.Estructura.Sedes;

public class SedeOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? SedeId { get; set; }
}
