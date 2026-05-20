using edificio_digital.Models.Recursos.HistorialTipoAmbiente;

namespace edificio_digital.Service.Recursos.HistorialTipoAmbiente;

// Contrato de trazabilidad de cambio de tipo de ambiente (RF09).
public interface IHistorialTipoAmbienteService
{
    Task<IReadOnlyList<HistorialTipoAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        CancellationToken cancellationToken = default);

    Task<HistorialTipoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Registra historial y actualiza el tipo del ambiente.
    Task<HistorialTipoAmbienteOperationResultDto> RegistrarCambioAsync(
        RegistrarCambioTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default);
}
