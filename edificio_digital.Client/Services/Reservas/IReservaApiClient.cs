using edificio_digital.Models.Estructura.Ambientes;
using edificio_digital.Models.Reservas.Reservas;

namespace edificio_digital.Client.Services.Reservas;

public interface IReservaApiClient
{
    Task<IReadOnlyList<ReservaListItemDto>> ListAdminAsync(
        string? estado = null,
        CancellationToken cancellationToken = default);

    Task<ReservaOperationResultDto> CambiarEstadoAdminAsync(
        Guid id,
        CambiarEstadoReservaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReservaListItemDto>> ListMisReservasAsync(
        string? estado = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AmbienteListItemDto>> ListAmbientesReservablesAsync(
        CancellationToken cancellationToken = default);

    Task<ReservaApiResult> CrearAsync(
        CrearReservaRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ReservaApiResult> CancelarAsync(Guid id, CancellationToken cancellationToken = default);
}
