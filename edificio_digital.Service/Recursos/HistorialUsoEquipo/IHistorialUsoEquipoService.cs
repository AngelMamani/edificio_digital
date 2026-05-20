using edificio_digital.Models.Recursos.HistorialUsoEquipo;

namespace edificio_digital.Service.Recursos.HistorialUsoEquipo;

// Contrato de historial de uso de equipos (RF10).
public interface IHistorialUsoEquipoService
{
    Task<IReadOnlyList<HistorialUsoEquipoListItemDto>> ListAsync(
        Guid? equipoId = null,
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default);

    Task<HistorialUsoEquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<HistorialUsoEquipoOperationResultDto> RegistrarInicioAsync(
        RegistrarInicioUsoEquipoRequestDto request,
        CancellationToken cancellationToken = default);

    Task<HistorialUsoEquipoOperationResultDto> CerrarUsoAsync(
        Guid registroId,
        CerrarUsoEquipoRequestDto request,
        CancellationToken cancellationToken = default);
}
