namespace edificio_digital.Models.Domain.Usuarios;

/// <summary>
/// Listado de usuarios (ya usado por capas externas).
/// Para el CRUD completo, Application usará también
/// <see cref="IUsuarioQueryRepository"/> e <see cref="IUsuarioCommandRepository"/>.
/// </summary>
public interface IUsuarioRepository
{
    Task<IReadOnlyList<Usuario>> ListAsync(CancellationToken cancellationToken = default);
}
