using edificio_digital.Models.Seguridad.Permisos;

namespace edificio_digital.Service.Seguridad.Permisos;

// Contrato de catálogo de permisos (RF13). Tabla seguridad.permisos.
public interface IPermisoService
{
    Task<IReadOnlyList<PermisoListItemDto>> ListAsync(
        string? recurso = null,
        CancellationToken cancellationToken = default);

    Task<PermisoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PermisoOperationResultDto> CreateAsync(
        CrearPermisoRequestDto request,
        CancellationToken cancellationToken = default);

    Task<PermisoOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarPermisoRequestDto request,
        CancellationToken cancellationToken = default);
}
