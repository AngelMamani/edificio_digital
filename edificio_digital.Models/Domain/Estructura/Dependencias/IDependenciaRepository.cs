namespace edificio_digital.Models.Domain.Estructura.Dependencias;

public interface IDependenciaRepository
{
    Task<IReadOnlyList<Dependencia>> ListAsync(
        Guid? sedeId = null,
        bool soloActivas = false,
        CancellationToken cancellationToken = default);
}
