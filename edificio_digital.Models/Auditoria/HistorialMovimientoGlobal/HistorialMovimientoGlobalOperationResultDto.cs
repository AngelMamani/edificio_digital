namespace edificio_digital.Models.Auditoria.HistorialMovimientoGlobal;

public class HistorialMovimientoGlobalOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RegistroId { get; set; }
}
