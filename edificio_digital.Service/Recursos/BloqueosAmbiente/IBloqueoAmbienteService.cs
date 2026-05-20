using edificio_digital.Models.Recursos.BloqueosAmbiente;

namespace edificio_digital.Service.Recursos.BloqueosAmbiente;

// Contrato de bloqueos operativos de ambientes (RF06/RF12).
public interface IBloqueoAmbienteService
{
    Task<IReadOnlyList<BloqueoAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);

    Task<BloqueoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<BloqueoAmbienteOperationResultDto> CrearAsync(
        CrearBloqueoAmbienteRequestDto request,
        Guid bloqueadoPorUsuarioId,
        CancellationToken cancellationToken = default);

    Task<BloqueoAmbienteOperationResultDto> DesbloquearAsync(
        Guid bloqueoId,
        Guid desbloqueadoPorUsuarioId,
        DesbloquearAmbienteRequestDto request,
        CancellationToken cancellationToken = default);
}
