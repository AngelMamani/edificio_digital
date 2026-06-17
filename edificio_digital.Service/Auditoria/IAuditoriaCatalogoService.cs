using edificio_digital.Models.Auditoria;

namespace edificio_digital.Service.Auditoria;

public interface IAuditoriaCatalogoService
{
    Task<IReadOnlyList<AuditoriaCatalogoCambioDto>> ListCambiosRecientesAsync(
        int limite = 100,
        Guid? dependenciaAmbitoId = null,
        CancellationToken cancellationToken = default);
}
