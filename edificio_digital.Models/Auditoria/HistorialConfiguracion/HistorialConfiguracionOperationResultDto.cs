namespace edificio_digital.Models.Auditoria.HistorialConfiguracion;

public class HistorialConfiguracionOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RegistroId { get; set; }
}
