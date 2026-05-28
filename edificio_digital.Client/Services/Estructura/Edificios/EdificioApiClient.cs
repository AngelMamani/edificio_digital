using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.Edificios;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.Edificios;

public sealed class EdificioApiClient(HttpClient http) : IEdificioApiClient
{
    public async Task<IReadOnlyList<EdificioListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"soloActivos={soloActivos.ToString().ToLowerInvariant()}"
        };

        if (sedeId.HasValue)
            query.Add($"sedeId={sedeId.Value}");

        var url = $"{Core.ApiRoutes.Estructura.Edificios.List}?{string.Join("&", query)}";
        return await http.GetFromJsonAsync<List<EdificioListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<EdificioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.Edificios.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EdificioDetailDto>(cancellationToken);
    }

    public async Task<EdificioApiResult> CreateAsync(
        CrearEdificioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.Edificios.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear el edificio.", cancellationToken);
    }

    public async Task<EdificioApiResult> UpdateAsync(
        Guid id,
        ActualizarEdificioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.Edificios.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el edificio.", cancellationToken);
    }

    public async Task<EdificioApiResult> DesactivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.DeleteAsync($"{Core.ApiRoutes.Estructura.Edificios.List}/{id}", cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo desactivar el edificio.", cancellationToken);
    }

    public Task<EdificioApiResult> ActivarAsync(
        Guid id,
        EdificioListItemDto edificio,
        CancellationToken cancellationToken = default)
    {
        var payload = new ActualizarEdificioRequestDto
        {
            SedeId = edificio.SedeId,
            Codigo = edificio.Codigo,
            Nombre = edificio.Nombre,
            Activo = true
        };
        return UpdateAsync(id, payload, cancellationToken);
    }

    public async Task<EdificioApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.Edificios.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el edificio.", cancellationToken);
    }

    private static async Task<EdificioApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<EdificioOperationResultDto>(cancellationToken);
                return EdificioApiResult.Ok(result?.EdificioId, result?.Message ?? string.Empty);
            }
            catch
            {
                return EdificioApiResult.Ok();
            }
        }

        return EdificioApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<EdificioOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
