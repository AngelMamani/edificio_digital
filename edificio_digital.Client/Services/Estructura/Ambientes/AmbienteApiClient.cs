using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.Ambientes;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.Ambientes;

public sealed class AmbienteApiClient(HttpClient http) : IAmbienteApiClient
{
    public async Task<IReadOnlyList<AmbienteListItemDto>> ListAsync(
        Guid? pisoId = null,
        Guid? dependenciaId = null,
        bool soloPublicables = false,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"soloPublicables={soloPublicables.ToString().ToLowerInvariant()}"
        };

        if (pisoId.HasValue)
            query.Add($"pisoId={pisoId.Value}");
        if (dependenciaId.HasValue)
            query.Add($"dependenciaId={dependenciaId.Value}");

        var url = $"{Core.ApiRoutes.Estructura.Ambientes.List}?{string.Join("&", query)}";
        return await http.GetFromJsonAsync<List<AmbienteListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<AmbienteDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.Ambientes.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AmbienteDetailDto>(cancellationToken);
    }

    public async Task<AmbienteApiResult> CreateAsync(
        CrearAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.Ambientes.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear el ambiente.", cancellationToken);
    }

    public async Task<AmbienteApiResult> UpdateAsync(
        Guid id,
        ActualizarAmbienteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.Ambientes.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el ambiente.", cancellationToken);
    }

    public async Task<AmbienteApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.Ambientes.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el ambiente.", cancellationToken);
    }

    private static async Task<AmbienteApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<AmbienteOperationResultDto>(cancellationToken);
                return AmbienteApiResult.Ok(result?.AmbienteId, result?.Message ?? string.Empty);
            }
            catch
            {
                return AmbienteApiResult.Ok();
            }
        }

        return AmbienteApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<AmbienteOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
