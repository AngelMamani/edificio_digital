namespace edificio_digital.Models.Domain.Estructura.Sedes;

public interface ISedeCommandRepository
{
    Task AddAsync(Sede sede, CancellationToken cancellationToken = default);

    Task UpdateAsync(Sede sede, CancellationToken cancellationToken = default);

    Task SetActivoAsync(Guid sedeId, bool activo, CancellationToken cancellationToken = default);
}
