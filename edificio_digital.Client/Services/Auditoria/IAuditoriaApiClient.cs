using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Auditoria.BitacoraAuditoria;
using edificio_digital.Models.Auditoria.HistorialLogin;

namespace edificio_digital.Client.Services.Auditoria;

public interface IAuditoriaApiClient
{
    Task<IReadOnlyList<AuditoriaCatalogoCambioDto>> ListCatalogoAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BitacoraAuditoriaListItemDto>> ListBitacoraAsync(
        string? tabla = null,
        CancellationToken cancellationToken = default);

    Task<BitacoraAuditoriaDetailDto?> GetBitacoraByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialLoginListItemDto>> ListHistorialLoginAsync(
        bool? exitoso = null,
        CancellationToken cancellationToken = default);

    Task<HistorialLoginDetailDto?> GetHistorialLoginByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
