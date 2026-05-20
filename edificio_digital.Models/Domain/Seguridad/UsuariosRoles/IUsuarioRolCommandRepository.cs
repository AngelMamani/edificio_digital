namespace edificio_digital.Models.Domain.Seguridad.UsuariosRoles;

public interface IUsuarioRolCommandRepository
{
    Task AddAsync(UsuarioRol asignacion, CancellationToken cancellationToken = default);

    Task UpdateAsync(UsuarioRol asignacion, CancellationToken cancellationToken = default);

    Task FinalizarVigenciaAsync(
        Guid usuarioRolId,
        DateTime vigenciaHasta,
        CancellationToken cancellationToken = default);
}
