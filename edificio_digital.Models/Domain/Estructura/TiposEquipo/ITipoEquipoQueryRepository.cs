namespace edificio_digital.Models.Domain.Estructura.TiposEquipo;

public interface ITipoEquipoQueryRepository
{
    Task<TipoEquipo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoAsync(
        string codigo,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNombreAsync(
        string nombre,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> TieneAmbientesConTipoAsync(Guid tipoEquipoId, CancellationToken cancellationToken = default);
}
