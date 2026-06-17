using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Estructura.Dependencias;

namespace edificio_digital.Service.Estructura.Dependencias;

// Contrato de dependencias (RF05). Unidades institucionales por sede.
public interface IDependenciaService
{
    // Lista dependencias; sedeId opcional; soloActivas filtra vigentes.
    Task<IReadOnlyList<DependenciaListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivas = false,
        CancellationToken cancellationToken = default);

    // Detalle por id; null si no existe.
    Task<DependenciaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Alta: sede activa, tipo válido, código único en la sede.
    Task<DependenciaOperationResultDto> CreateAsync(
        CrearDependenciaRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Actualiza sede, código, nombre, tipo y activo.
    Task<DependenciaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarDependenciaRequestDto request,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    // Activa o desactiva sin borrar (baja lógica).
    Task<DependenciaOperationResultDto> SetActivoAsync(
        Guid id,
        bool activo,
        AuditoriaRegistroContexto? auditoria = null,
        CancellationToken cancellationToken = default);

    Task<DependenciaOperationResultDto> DeletePermanentlyAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
