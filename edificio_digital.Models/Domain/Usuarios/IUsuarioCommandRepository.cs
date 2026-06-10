namespace edificio_digital.Models.Domain.Usuarios;

/// <summary>
/// Puerto de escritura. Infrastructure lo implementará (capa Entity).
/// Application valida reglas de flujo antes de invocar estos métodos.
/// </summary>
public interface IUsuarioCommandRepository
{
    Task AddAsync(
        Usuario usuario,
        string contrasenaHash,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken = default);

    Task SetActivoAsync(Guid userId, bool activo, CancellationToken cancellationToken = default);

    Task ReplaceRolesAsync(
        Guid userId,
        IReadOnlyList<string> roleCodigos,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);
}
