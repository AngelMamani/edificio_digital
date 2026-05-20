namespace edificio_digital.Models.Domain.Seguridad.UsuariosRoles;

public interface IUsuarioRolRepository
{
    Task<IReadOnlyList<UsuarioRol>> ListAsync(
        Guid? usuarioId = null,
        Guid? rolId = null,
        bool soloVigentes = false,
        CancellationToken cancellationToken = default);
}
