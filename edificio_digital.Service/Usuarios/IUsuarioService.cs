using edificio_digital.Models.Usuarios;

namespace edificio_digital.Service.Usuarios;

// Contrato de administración de usuarios (Application). Orquesta validaciones y repositorios; no HTTP ni BD directa.
public interface IUsuarioService
{
    // Lista todos los usuarios para pantallas de administración (tabla/resumen).
    Task<IReadOnlyList<UsuarioListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    // Detalle de un usuario por id; null si no existe.
    Task<UsuarioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Alta: valida datos, roles, unicidad email/usuario, hashea contraseña y persiste.
    Task<UsuarioOperationResultDto> CreateAsync(
        CrearUsuarioRequestDto request,
        CancellationToken cancellationToken = default);

    // Edición: mismas reglas que crear; no cambia contraseña aquí.
    Task<UsuarioOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarUsuarioRequestDto request,
        CancellationToken cancellationToken = default);

    Task<UsuarioOperationResultDto> DeletePermanentlyAsync(Guid id, CancellationToken cancellationToken = default);
}
