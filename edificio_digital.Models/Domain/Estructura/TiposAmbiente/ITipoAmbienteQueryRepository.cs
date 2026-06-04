namespace edificio_digital.Models.Domain.Estructura.TiposAmbiente;

public interface ITipoAmbienteQueryRepository
{
    Task<TipoAmbiente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TipoAmbiente?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNombreAsync(
        string nombre,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> TieneAmbientesConCodigoAsync(string codigo, CancellationToken cancellationToken = default);
}
