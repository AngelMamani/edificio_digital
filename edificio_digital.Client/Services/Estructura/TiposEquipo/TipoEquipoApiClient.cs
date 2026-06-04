using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.TiposEquipo;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.TiposEquipo;

public sealed class TipoEquipoApiClient(HttpClient http) : ITipoEquipoApiClient
{
    public async Task<IReadOnlyList<TipoEquipoListItemDto>> ListAsync(
        CancellationToken cancellationToken = default) =>
        await http.GetFromJsonAsync<List<TipoEquipoListItemDto>>(
            Core.ApiRoutes.Estructura.TiposEquipo.List,
            cancellationToken) ?? [];

    public async Task<TipoEquipoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.TiposEquipo.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TipoEquipoDetailDto>(cancellationToken);
    }

    public async Task<TipoEquipoApiResult> CreateAsync(
        CrearTipoEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.TiposEquipo.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear el tipo de equipo.", cancellationToken);
    }

    public async Task<TipoEquipoApiResult> UpdateAsync(
        Guid id,
        ActualizarTipoEquipoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.TiposEquipo.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el tipo de equipo.", cancellationToken);
    }

    public async Task<TipoEquipoApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.TiposEquipo.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el tipo de equipo.", cancellationToken);
    }

    private static async Task<TipoEquipoApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<TipoEquipoOperationResultDto>(cancellationToken);
                return TipoEquipoApiResult.Ok(result?.TipoEquipoId, result?.Message ?? string.Empty);
            }
            catch
            {
                return TipoEquipoApiResult.Ok();
            }
        }

        return TipoEquipoApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<TipoEquipoOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
