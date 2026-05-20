using edificio_digital.Models.Seguridad.UsuariosRoles;

namespace edificio_digital.Service.Seguridad.UsuariosRoles;

// Contrato de asignación usuario ↔ rol con vigencia (usuario.usuarios_roles).
public interface IUsuarioRolService
{
    Task<IReadOnlyList<UsuarioRolListItemDto>> ListAsync(
        Guid? usuarioId = null,
        Guid? rolId = null,
        bool soloVigentes = false,
        CancellationToken cancellationToken = default);

    Task<UsuarioRolDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UsuarioRolOperationResultDto> CreateAsync(
        CrearUsuarioRolRequestDto request,
        CancellationToken cancellationToken = default);

    Task<UsuarioRolOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarUsuarioRolRequestDto request,
        CancellationToken cancellationToken = default);

    Task<UsuarioRolOperationResultDto> FinalizarVigenciaAsync(
        Guid id,
        FinalizarUsuarioRolRequestDto request,
        CancellationToken cancellationToken = default);
}
