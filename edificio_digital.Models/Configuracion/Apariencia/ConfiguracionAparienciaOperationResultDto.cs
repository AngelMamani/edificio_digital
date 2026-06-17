namespace edificio_digital.Models.Configuracion.Apariencia;

public class ConfiguracionAparienciaOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public ConfiguracionAparienciaDto? Configuracion { get; set; }
}
