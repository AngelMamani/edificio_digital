namespace edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;

// Puerto de consultas y comprobaciones de bloqueos vigentes.
public interface IBloqueoAmbienteQueryRepository
{
    Task<BloqueoAmbiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Comprueba si el ambiente tiene un bloqueo activo (para evitar duplicados en Application).
    Task<bool> ExisteBloqueoVigenteEnAmbienteAsync(
        Guid ambienteId,
        Guid? excludeBloqueoId = null,
        CancellationToken cancellationToken = default);
}
