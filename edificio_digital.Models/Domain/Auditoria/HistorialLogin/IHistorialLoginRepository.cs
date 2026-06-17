namespace edificio_digital.Models.Domain.Auditoria.HistorialLogin;

public interface IHistorialLoginRepository
{
    Task<IReadOnlyList<HistorialLogin>> ListAsync(
        string? usuarioIntentado = null,
        bool? exitoso = null,
        Guid? dependenciaAmbitoId = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);
}
