using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.TiposAmbiente;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.TiposAmbiente;

public sealed class TipoAmbienteApiClient(HttpClient http) : ITipoAmbienteApiClient
{
    public async Task<IReadOnlyList<TipoAmbienteListItemDto>> ListAsync(
        CancellationToken cancellationToken = default) =>
        await http.GetFromJsonAsync<List<TipoAmbienteListItemDto>>(
            Core.ApiRoutes.Estructura.TiposAmbiente.List,
            cancellationToken) ?? [];

    public async Task<TipoAmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.TiposAmbiente.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TipoAmbienteDetailDto>(cancellationToken);
    }

    public async Task<TipoAmbienteApiResult> CreateAsync(
        CrearTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.TiposAmbiente.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear el tipo de ambiente.", cancellationToken);
    }

    public async Task<TipoAmbienteApiResult> UpdateAsync(
        Guid id,
        ActualizarTipoAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.TiposAmbiente.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el tipo de ambiente.", cancellationToken);
    }

    public async Task<TipoAmbienteApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.TiposAmbiente.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el tipo de ambiente.", cancellationToken);
    }

    private static async Task<TipoAmbienteApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<TipoAmbienteOperationResultDto>(cancellationToken);
                return TipoAmbienteApiResult.Ok(result?.TipoAmbienteId, result?.Message ?? string.Empty);
            }
            catch
            {
                return TipoAmbienteApiResult.Ok();
            }
        }

        return TipoAmbienteApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<TipoAmbienteOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
