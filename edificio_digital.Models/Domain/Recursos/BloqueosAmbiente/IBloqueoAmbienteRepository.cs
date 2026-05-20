namespace edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;

// Puerto de lectura: listado de bloqueos con filtros.
public interface IBloqueoAmbienteRepository
{
    Task<IReadOnlyList<BloqueoAmbiente>> ListAsync(
        Guid? ambienteId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);
}
