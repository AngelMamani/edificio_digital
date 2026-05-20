namespace edificio_digital.Models.Domain.Estructura.Edificios;

public interface IEdificioRepository
{
    Task<IReadOnlyList<Edificio>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);
}
