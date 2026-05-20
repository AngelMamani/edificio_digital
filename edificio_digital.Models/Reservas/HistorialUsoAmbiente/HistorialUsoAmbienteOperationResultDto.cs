namespace edificio_digital.Models.Reservas.HistorialUsoAmbiente;

public class HistorialUsoAmbienteOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RegistroId { get; set; }
}
