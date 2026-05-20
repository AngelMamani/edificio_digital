namespace edificio_digital.Models.Domain.Usuarios;

/// <summary>
/// Puerto de lectura. Infrastructure lo implementará (capa Entity).
/// Application orquesta estos métodos en casos de uso.
/// </summary>
public interface IUsuarioQueryRepository
{
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNombreUsuarioAsync(
        string nombreUsuario,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default);

    // Usuarios activos con rol vigente (p. ej. evitar dejar el sistema sin admin).
    Task<int> CountActiveUsersWithRoleAsync(
        string roleCodigo,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default);
}
