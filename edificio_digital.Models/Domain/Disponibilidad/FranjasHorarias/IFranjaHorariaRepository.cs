namespace edificio_digital.Models.Domain.Disponibilidad.FranjasHorarias;

// Puerto de lectura: listado del catálogo de franjas horarias.
public interface IFranjaHorariaRepository
{
    Task<IReadOnlyList<FranjaHoraria>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default);
}
