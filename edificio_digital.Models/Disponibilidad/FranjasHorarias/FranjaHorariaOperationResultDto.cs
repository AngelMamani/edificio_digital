namespace edificio_digital.Models.Disponibilidad.FranjasHorarias;

public class FranjaHorariaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? FranjaHorariaId { get; set; }
}
