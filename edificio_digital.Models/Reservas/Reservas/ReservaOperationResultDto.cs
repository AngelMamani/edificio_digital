namespace edificio_digital.Models.Reservas.Reservas;

public class ReservaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? ReservaId { get; set; }
}
