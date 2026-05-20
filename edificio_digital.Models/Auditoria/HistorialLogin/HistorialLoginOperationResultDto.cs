namespace edificio_digital.Models.Auditoria.HistorialLogin;

public class HistorialLoginOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RegistroId { get; set; }
}
