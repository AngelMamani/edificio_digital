namespace edificio_digital.Models.Recursos.HistorialTipoAmbiente;

public class HistorialTipoAmbienteOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RegistroId { get; set; }
}
