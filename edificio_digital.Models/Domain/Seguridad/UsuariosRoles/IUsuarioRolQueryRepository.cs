namespace edificio_digital.Models.Domain.Seguridad.UsuariosRoles;

public interface IUsuarioRolQueryRepository
{
    Task<UsuarioRol?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsVigenciaDuplicadaAsync(
        Guid usuarioId,
        Guid rolId,
        DateTime vigenciaDesde,
        Guid? excludeUsuarioRolId = null,
        CancellationToken cancellationToken = default);
}
