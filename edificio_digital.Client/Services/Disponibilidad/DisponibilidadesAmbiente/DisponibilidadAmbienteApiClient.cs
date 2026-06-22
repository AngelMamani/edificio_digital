using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Disponibilidad.DisponibilidadesAmbiente;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Disponibilidad.DisponibilidadesAmbiente;

public sealed class DisponibilidadAmbienteApiClient(HttpClient http) : IDisponibilidadAmbienteApiClient
{
    private static string BaseUrl => Core.ApiRoutes.Disponibilidad.DisponibilidadesAmbiente.List;

    public async Task<IReadOnlyList<DisponibilidadAmbienteListItemDto>> ListAsync(
        Guid? ambienteId = null,
        CancellationToken cancellationToken = default)
    {
        var url = BaseUrl;
        if (ambienteId is Guid id)
            url += $"?ambienteId={id}";

        return await http.GetFromJsonAsync<List<DisponibilidadAmbienteListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<DisponibilidadAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{BaseUrl}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DisponibilidadAmbienteDetailDto>(cancellationToken);
    }

    public Task<DisponibilidadAmbienteApiResult> CreateAsync(
        CrearDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default) =>
        MutateAsync(
            () => http.PostAsJsonAsync(BaseUrl, request, cancellationToken),
            "No se pudo vincular la franja.",
            cancellationToken);

    public Task<DisponibilidadAmbienteApiResult> UpdateAsync(
        Guid id,
        ActualizarDisponibilidadAmbienteRequestDto request,
        CancellationToken cancellationToken = default) =>
        MutateAsync(
            () => http.PutAsJsonAsync($"{BaseUrl}/{id}", request, cancellationToken),
            "No se pudo actualizar la disponibilidad.",
            cancellationToken);

    public Task<DisponibilidadAmbienteApiResult> SetDisponibleAsync(
        Guid id,
        bool disponible,
        CancellationToken cancellationToken = default) =>
        MutateAsync(
            () => http.PatchAsJsonAsync(
                $"{BaseUrl}/{id}/disponible",
                new SetDisponibilidadAmbienteRequestDto { Disponible = disponible },
                cancellationToken),
            "No se pudo cambiar la disponibilidad.",
            cancellationToken);

    public Task<DisponibilidadAmbienteApiResult> VincularFranjasCatalogoAsync(
        Guid ambienteId,
        CancellationToken cancellationToken = default) =>
        MutateAsync(
            () => http.PostAsync($"{BaseUrl}/vincular-franjas-catalogo?ambienteId={ambienteId}", null, cancellationToken),
            "No se pudieron vincular las franjas del catálogo.",
            cancellationToken);

    private static async Task<DisponibilidadAmbienteApiResult> MutateAsync(
        Func<Task<HttpResponseMessage>> send,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        var response = await send();
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<DisponibilidadAmbienteOperationResultDto>(cancellationToken);
                return DisponibilidadAmbienteApiResult.Ok(result?.Message ?? string.Empty, result?.DisponibilidadAmbienteId);
            }
            catch
            {
                return DisponibilidadAmbienteApiResult.Ok();
            }
        }

        return DisponibilidadAmbienteApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<DisponibilidadAmbienteOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
