using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Estructura.Sedes;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Estructura.Sedes;

public sealed class SedeApiClient(HttpClient http) : ISedeApiClient
{
    public async Task<IReadOnlyList<SedeListItemDto>> ListAsync(
        bool soloActivas,
        CancellationToken cancellationToken = default)
    {
        var url = $"{Core.ApiRoutes.Estructura.Sedes.List}?soloActivas={soloActivas.ToString().ToLowerInvariant()}";
        return await http.GetFromJsonAsync<List<SedeListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<SedeDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Estructura.Sedes.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SedeDetailDto>(cancellationToken);
    }

    public async Task<SedeApiResult> CreateAsync(
        CrearSedeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Estructura.Sedes.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear la sede.", cancellationToken);
    }

    public async Task<SedeApiResult> UpdateAsync(
        Guid id,
        ActualizarSedeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Estructura.Sedes.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar la sede.", cancellationToken);
    }

    public async Task<SedeApiResult> DesactivarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.DeleteAsync($"{Core.ApiRoutes.Estructura.Sedes.List}/{id}", cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo desactivar la sede.", cancellationToken);
    }

    public Task<SedeApiResult> ActivarAsync(
        Guid id,
        SedeListItemDto sede,
        CancellationToken cancellationToken = default)
    {
        var payload = new ActualizarSedeRequestDto
        {
            Codigo = sede.Codigo,
            Nombre = sede.Nombre,
            Direccion = sede.Direccion,
            Activo = true
        };
        return UpdateAsync(id, payload, cancellationToken);
    }

    public async Task<SedeApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Estructura.Sedes.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar la sede.", cancellationToken);
    }

    private static async Task<SedeApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<SedeOperationResultDto>(cancellationToken);
                return SedeApiResult.Ok(result?.SedeId, result?.Message ?? string.Empty);
            }
            catch
            {
                return SedeApiResult.Ok();
            }
        }

        return SedeApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<SedeOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
