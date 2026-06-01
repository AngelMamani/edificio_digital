using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.Pisos;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.Pisos;

public sealed class PisoApiClient(HttpClient http) : IPisoApiClient
{
    public async Task<IReadOnlyList<PisoListItemDto>> ListAsync(
        Guid? edificioId = null,
        bool soloActivos = false,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"soloActivos={soloActivos.ToString().ToLowerInvariant()}"
        };

        if (edificioId.HasValue)
            query.Add($"edificioId={edificioId.Value}");

        var url = $"{Core.ApiRoutes.Estructura.Pisos.List}?{string.Join("&", query)}";
        return await http.GetFromJsonAsync<List<PisoListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<PisoDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.Pisos.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PisoDetailDto>(cancellationToken);
    }

    public async Task<PisoApiResult> CreateAsync(
        CrearPisoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.Pisos.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear el piso.", cancellationToken);
    }

    public async Task<PisoApiResult> SincronizarAsync(
        SincronizarPisosRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.Pisos.Sincronizar, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudieron generar los pisos.", cancellationToken);
    }

    public async Task<PisoApiResult> UpdateAsync(
        Guid id,
        ActualizarPisoRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.Pisos.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el piso.", cancellationToken);
    }

    public async Task<PisoApiResult> DesactivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.DeleteAsync($"{Core.ApiRoutes.Estructura.Pisos.List}/{id}", cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo desactivar el piso.", cancellationToken);
    }

    public Task<PisoApiResult> ActivarAsync(
        Guid id,
        PisoListItemDto piso,
        CancellationToken cancellationToken = default)
    {
        var payload = new ActualizarPisoRequestDto
        {
            EdificioId = piso.EdificioId,
            Numero = piso.Numero,
            Nombre = piso.Nombre,
            Activo = true
        };
        return UpdateAsync(id, payload, cancellationToken);
    }

    public async Task<PisoApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.Pisos.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el piso.", cancellationToken);
    }

    private static async Task<PisoApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<PisoOperationResultDto>(cancellationToken);
                return PisoApiResult.Ok(result?.PisoId, result?.Message ?? string.Empty);
            }
            catch
            {
                return PisoApiResult.Ok();
            }
        }

        return PisoApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<PisoOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
