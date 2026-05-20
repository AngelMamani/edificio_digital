namespace edificio_digital.Models.Domain.Auditoria.HistorialConfiguracion;

public interface IHistorialConfiguracionRepository
{
    Task<IReadOnlyList<HistorialConfiguracion>> ListAsync(
        string? modulo = null,
        string? claveConfiguracion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);
}
