using edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;

namespace edificio_digital.Client.Services.Disponibilidad.DisponibilidadesAmbiente;

public interface IDisponibilidadAmbienteApiClient
{
    Task<IReadOnlyList<DisponibilidadAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteApiResult> CreateAsync(
        CrearDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteApiResult> UpdateAsync(
        Guid id,
        ActualizarDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteApiResult> SetDisponibleAsync(
        Guid id,
        bool disponible,
        CancellationToken cancellationToken = default);

    Task<DisponibilidadAmbienteApiResult> VincularFranjasCatalogoAsync(
        Guid ambienteId,
        CancellationToken cancellationToken = default);
}

public sealed record DisponibilidadAmbienteApiResult(
    bool IsSuccess,
    string Message,
    Guid? DisponibilidadAmbienteId = null)
{
    public static DisponibilidadAmbienteApiResult Ok(string message = "", Guid? id = null) =>
        new(true, message, id);

    public static DisponibilidadAmbienteApiResult Fail(string message) =>
        new(false, message);
}
