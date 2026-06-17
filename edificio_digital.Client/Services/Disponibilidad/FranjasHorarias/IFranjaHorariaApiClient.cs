using edificio_digital.Models.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;

public interface IFranjaHorariaApiClient
{
    Task<IReadOnlyList<FranjaHorariaListItemDto>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default);

    Task<FranjaHorariaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<FranjaHorariaApiResult> CreateAsync(
        CrearFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<FranjaHorariaApiResult> UpdateAsync(
        Guid id,
        ActualizarFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<FranjaHorariaApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
