namespace edificio_digital.Models.Estructura.Edificios;

public class EdificioOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? EdificioId { get; set; }
}
