namespace edificio_digital.Models.Domain.Estructura.Pisos;

public interface IPisoRepository
{
    Task<IReadOnlyList<Piso>> ListAsync(
        Guid? edificioId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default);
}
