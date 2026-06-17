using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Service.Estructura.Ambientes;

// Contrato de ambientes (RF02, RF04, RF06). Espacios físicos en un piso.
public interface IAmbienteService
{
    // Lista ambientes; filtros opcionales por piso, dependencia o solo publicables.
    Task<IReadOnlyList<AmbienteListItemDto>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default);

    // Detalle por id; null si no existe.
    Task<AmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Alta: piso y dependencia activos, tipo/estado válidos, código único en el piso.
    Task<AmbienteOperationResultDto> CreateAsync(
        CrearAmbienteRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Actualiza datos del ambiente.
    Task<AmbienteOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarAmbienteRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Cambia estado (ACTIVO, BLOQUEADO, INACTIVO).
    Task<AmbienteOperationResultDto> SetEstadoAsync(
        Guid id,
        string estado,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<AmbienteOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
