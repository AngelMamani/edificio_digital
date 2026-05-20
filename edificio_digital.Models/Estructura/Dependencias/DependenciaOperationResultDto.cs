namespace edificio_digital.Models.Estructura.Dependencias;

public class DependenciaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? DependenciaId { get; set; }
}
