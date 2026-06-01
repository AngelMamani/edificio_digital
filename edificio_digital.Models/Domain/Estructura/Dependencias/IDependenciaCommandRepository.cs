namespace edificio_digital.Models.Domain.Estructura.Dependencias;

public interface IDependenciaCommandRepository
{
    Task AddAsync(Dependencia dependencia, CancellationToken cancellationToken = default);

    Task UpdateAsync(Dependencia dependencia, CancellationToken cancellationToken = default);

    Task SetActivoAsync(Guid dependenciaId, bool activo, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid dependenciaId, CancellationToken cancellationToken = default);
}
