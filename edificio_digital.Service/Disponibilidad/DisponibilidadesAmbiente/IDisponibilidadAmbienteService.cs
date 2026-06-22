using edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

namespace edificio_digital.Service.Disponibilidad.DisponibilidadesAmbiente;

// Contrato de disponibilidad de ambientes por franja y vigencia (RF08).
public interface IDisponibilidadAmbienteService
{
    Task<IReadOnlyList<DisponibilidadAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        Guid? franjaHorariaId = null,
        bool soloDisponibles = false,
        DateOnly? vigenteEn = null,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteOperationResultDto> CreateAsync(
        CrearDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteOperationResultDto> UpdateAsync(
        Guid id,
        ActualizarDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteOperationResultDto> SetDisponibleAsync(
        Guid id,
        bool disponible,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteOperationResultDto> VincularFranjasCatalogoAsync(
        Guid ambienteId,
        CancellationToken cancellationToken = default);
}
