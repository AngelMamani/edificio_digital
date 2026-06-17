namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Puerto de escritura: mantenimiento del catálogo de franjas.
public interface IFranjaHorariaCommandRepository
{
    Task AddAsync(FranjaHoraria franja, CancellationToken cancellationToken = default);

    Task UpdateAsync(FranjaHoraria franja, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
