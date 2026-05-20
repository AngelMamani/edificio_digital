namespace edificio_digital.Models.Domain.Estructura.Sedes;

public interface ISedeRepository
{
    Task<IReadOnlyList<Sede>> ListAsync(
        bool soloActivas = false,
        CancellationToken cancellationToken = default);
}
