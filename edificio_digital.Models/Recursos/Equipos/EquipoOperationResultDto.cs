namespace edificio_digital.Models.Recursos.Equipos;

// Resultado de operaciones de escritura (crear/actualizar/cambiar estado).
public class EquipoOperationResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? EquipoId { get; set; }
}
