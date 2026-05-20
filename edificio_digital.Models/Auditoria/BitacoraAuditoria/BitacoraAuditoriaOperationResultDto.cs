namespace edificio_digital.Models.Auditoria.BitacoraAuditoria;

public class BitacoraAuditoriaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RegistroId { get; set; }
}
