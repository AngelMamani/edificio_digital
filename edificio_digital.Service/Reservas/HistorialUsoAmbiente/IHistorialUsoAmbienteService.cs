using edificio_digital.Models.Reservas.HistorialUsoAmbiente;

namespace edificio_digital.Service.Reservas.HistorialUsoAmbiente;

// Contrato de trazabilidad de uso real de ambientes (RF10/RF12).
public interface IHistorialUsoAmbienteService
{
    Task<IReadOnlyList<HistorialUsoAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        Guid? reservaId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default);

    Task<HistorialUsoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<HistorialUsoAmbienteOperationResultDto> RegistrarInicioAsync(
        RegistrarInicioUsoAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<HistorialUsoAmbienteOperationResultDto> CerrarUsoAsync(
        Guid registroId,
        CerrarUsoAmbienteRequestDto request,
        CancellationToken cancellationToken = default);
}
