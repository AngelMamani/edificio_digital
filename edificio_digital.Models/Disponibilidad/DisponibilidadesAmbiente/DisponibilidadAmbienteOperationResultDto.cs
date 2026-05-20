namespace edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

public class DisponibilidadAmbienteOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? DisponibilidadAmbienteId { get; set; }
}
