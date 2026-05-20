namespace edificio_digital.Models.Reservas.PrioridadesReserva;

public class PrioridadReservaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? PrioridadReservaId { get; set; }
}
