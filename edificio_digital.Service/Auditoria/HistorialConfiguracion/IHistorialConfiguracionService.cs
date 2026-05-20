using edificio_digital.Models.Auditoria.HistorialConfiguracion;

namespace edificio_digital.Service.Auditoria.HistorialConfiguracion;

// Contrato de historial de cambios de configuración (RF15, append-only).
public interface IHistorialConfiguracionService
{
    Task<IReadOnlyList<HistorialConfiguracionListItemDto>> ListAsync(
        string? modulo = null,
        string? claveConfiguracion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);

    Task<HistorialConfiguracionDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<HistorialConfiguracionOperationResultDto> RegistrarAsync(
        RegistrarHistorialConfiguracionRequestDto request,
        CancellationToken cancellationToken = default);
}
