namespace edificio_digital.Models.Domain.Estructura.Dependencias;

public interface IDependenciaQueryRepository
{
    Task<Dependencia?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodigoEnSedeAsync(
        Guid sedeId,
        string codigo,
        Guid? excludeDependenciaId = null,
        CancellationToken cancellationToken = default);
}
