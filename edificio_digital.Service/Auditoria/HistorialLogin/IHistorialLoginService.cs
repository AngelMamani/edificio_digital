using edificio_digital.Models.Auditoria.HistorialLogin;

namespace edificio_digital.Service.Auditoria.HistorialLogin;

// Contrato de historial de intentos de login (RF15, append-only).
public interface IHistorialLoginService
{
    Task<IReadOnlyList<HistorialLoginListItemDto>> ListAsync(
        string? usuarioIntentado = null,
        bool? exitoso = null,
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);

    Task<bool> PerteneceADependenciaAsync(
        Guid id,
        Guid dependenciaId,
        CancellationToken cancellationToken = default);

    Task<HistorialLoginDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<HistorialLoginOperationResultDto> RegistrarAsync(
        RegistrarHistorialLoginRequestDto request,
        CancellationToken cancellationToken = default);
}
