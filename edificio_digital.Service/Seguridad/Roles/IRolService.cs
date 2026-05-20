using edificio_digital.Models.Seguridad.Roles;

namespace edificio_digital.Service.Seguridad.Roles;

// Contrato de catálogo de roles (RF13). Tabla usuario.roles.
public interface IRolService
{
    Task<IReadOnlyList<RolListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<RolDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<RolOperationResultDto> CreateAsync(
        CrearRolRequestDto request,
        CancellationToken cancellationToken = default);

    Task<RolOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarRolRequestDto request,
        CancellationToken cancellationToken = default);
}
