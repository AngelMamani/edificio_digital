namespace edificio_digital.Models.Domain.Estructura.AmbienteEquipamiento;

public interface IAmbienteEquipamientoRepository
{
    Task<IReadOnlyList<AmbienteEquipamientoLinea>> ListByAmbienteAsync(
        Guid ambienteId,
        CancellationToken cancellationToken = default);

    Task ReplaceForAmbienteAsync(
        Guid ambienteId,
        IReadOnlyList<AmbienteEquipamientoLinea> lineas,
        CancellationToken cancellationToken = default);
}
