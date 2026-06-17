using edificio_digital.Models.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Service.Disponibilidad.FranjasHorarias;

// Contrato del catálogo de franjas horarias (RF09).
public interface IFranjaHorariaService
{
    Task<IReadOnlyList<FranjaHorariaListItemDto>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default);

    Task<FranjaHorariaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<FranjaHorariaOperationResultDto> CreateAsync(
        CrearFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<FranjaHorariaOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<FranjaHorariaOperationResultDto> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
