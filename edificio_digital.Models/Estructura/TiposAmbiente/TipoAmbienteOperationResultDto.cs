namespace edificio_digital.Models.Estructura.TiposAmbiente;

public class TipoAmbienteOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? TipoAmbienteId { get; set; }
}
