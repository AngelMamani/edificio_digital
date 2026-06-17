namespace edificio_digital.Models.Domain.Auditoria;

public record AuditoriaCatalogoCambio(
    string Entidad,
    Guid RegistroId,
    string RegistroNombre,
    string? RegistroCodigo,
    DateTime? CreadoEn,
    Guid? CreadoPorUsuarioId,
    DateTime? ModificadoEn,
    Guid? ModificadoPorUsuarioId);

public interface IAuditoriaCatalogoRepository
{
    Task<IReadOnlyList<AuditoriaCatalogoCambio>> ListCambiosRecientesAsync(
        int limite = 100,
        Guid? dependenciaAmbitoId = null,
        CancellationToken cancellationToken = default);
}
