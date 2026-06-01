using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.Dependencias;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.Dependencias;

public sealed class DependenciaApiClient(HttpClient http) : IDependenciaApiClient
{
    public async Task<IReadOnlyList<DependenciaListItemDto>> ListAsync(
        Guid? sedeId = null,
        bool soloActivas = false,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"soloActivas={soloActivas.ToString().ToLowerInvariant()}"
        };

        if (sedeId.HasValue)
            query.Add($"sedeId={sedeId.Value}");

        var url = $"{Core.ApiRoutes.Estructura.Dependencias.List}?{string.Join("&", query)}";
        return await http.GetFromJsonAsync<List<DependenciaListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<DependenciaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.Dependencias.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DependenciaDetailDto>(cancellationToken);
    }

    public async Task<DependenciaApiResult> CreateAsync(
        CrearDependenciaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.Dependencias.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear la dependencia.", cancellationToken);
    }

    public async Task<DependenciaApiResult> UpdateAsync(
        Guid id,
        ActualizarDependenciaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.Dependencias.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar la dependencia.", cancellationToken);
    }

    public async Task<DependenciaApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.Dependencias.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar la dependencia.", cancellationToken);
    }

    private static async Task<DependenciaApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<DependenciaOperationResultDto>(cancellationToken);
                return DependenciaApiResult.Ok(result?.DependenciaId, result?.Message ?? string.Empty);
            }
            catch
            {
                return DependenciaApiResult.Ok();
            }
        }

        return DependenciaApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<DependenciaOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
