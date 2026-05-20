namespace edificio_digital.Models.Domain.Recursos.BloqueosAmbiente;

// Puerto de escritura: registrar bloqueo y cerrarlo (desbloqueo).
public interface IBloqueoAmbienteCommandRepository
{
    Task AddAsync(BloqueoAmbiente bloqueo, CancellationToken cancellationToken = default);

    Task RegistrarDesbloqueoAsync(
        Guid bloqueoId,
        Guid desbloqueadoPorUsuarioId,
        string motivoDesbloqueo,
        DateTime desbloqueadoEn,
        CancellationToken cancellationToken = default);
}
