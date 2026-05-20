namespace edificio_digital.Models.Reservas.ReservasCalendarioDia;

public class ReservaCalendarioDiaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? ReservaCalendarioDiaId { get; set; }
}
