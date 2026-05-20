namespace edificio_digital.Models.Recursos.BloqueosAmbiente;

public class BloqueoAmbienteOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? BloqueoId { get; set; }
}
