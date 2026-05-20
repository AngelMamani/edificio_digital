using edificio_digital.Models.Auditoria.HistorialMovimientoGlobal;

namespace edificio_digital.Service.Auditoria.HistorialMovimientoGlobal;

// Contrato de movimientos globales transversales (RF15, append-only).
public interface IHistorialMovimientoGlobalService
{
    Task<IReadOnlyList<HistorialMovimientoGlobalListItemDto>> ListAsync(
        string? entidad = null,
        string? entidadId = null,
        string? accion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);

    Task<HistorialMovimientoGlobalDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<HistorialMovimientoGlobalOperationResultDto> RegistrarAsync(
        RegistrarHistorialMovimientoGlobalRequestDto request,
        CancellationToken cancellationToken = default);
}
