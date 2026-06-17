using System.Net.Http.Json;
using edificio_digital.Models.Estructura.Ambientes;
using edificio_digital.Models.Reservas.Reservas;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Reservas;

public sealed class ReservaApiClient(HttpClient http) : IReservaApiClient
{
    public async Task<IReadOnlyList<ReservaListItemDto>> ListAdminAsync(
        string? estado = null,
        CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Reservas.Gestion.List;
        if (!string.IsNullOrWhiteSpace(estado))
            url += $"?estado={Uri.EscapeDataString(estado)}";

        return await http.GetFromJsonAsync<List<ReservaListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<ReservaOperationResultDto> CambiarEstadoAdminAsync(
        Guid id,
        CambiarEstadoReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync(
            $"{Core.ApiRoutes.Reservas.Gestion.List}/{id}/estado",
            request,
            cancellationToken);

        return await response.Content.ReadFromJsonAsync<ReservaOperationResultDto>(cancellationToken)
            ?? new ReservaOperationResultDto { IsSuccess = false, Message = "No se pudo actualizar el estado." };
    }

    public async Task<IReadOnlyList<ReservaListItemDto>> ListMisReservasAsync(
        string? estado = null,
        CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Solicitante.Reservas.List;
        if (!string.IsNullOrWhiteSpace(estado))
            url += $"?estado={Uri.EscapeDataString(estado)}";

        return await http.GetFromJsonAsync<List<ReservaListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<AmbienteListItemDto>> ListAmbientesReservablesAsync(
        CancellationToken cancellationToken = default) =>
        await http.GetFromJsonAsync<List<AmbienteListItemDto>>(
            Core.ApiRoutes.Solicitante.Ambientes.List,
            cancellationToken) ?? [];

    public async Task<ReservaApiResult> CrearAsync(
        CrearReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(
            Core.ApiRoutes.Solicitante.Reservas.List,
            request,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ReservaOperationResultDto>(cancellationToken);
            return ReservaApiResult.Ok(
                result?.Message ?? "Reserva creada.",
                result?.ReservaId);
        }

        var error = await response.Content.ReadFromJsonAsync<ReservaOperationResultDto>(cancellationToken);
        return ReservaApiResult.Fail(error?.Message ?? "No se pudo crear la reserva.");
    }

    public async Task<ReservaApiResult> CancelarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsync(
            Core.ApiRoutes.Solicitante.Reservas.Cancelar(id),
            null,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ReservaOperationResultDto>(cancellationToken);
            return ReservaApiResult.Ok(result?.Message ?? "Reserva cancelada.", id);
        }

        var error = await response.Content.ReadFromJsonAsync<ReservaOperationResultDto>(cancellationToken);
        return ReservaApiResult.Fail(error?.Message ?? "No se pudo cancelar la reserva.");
    }
}
