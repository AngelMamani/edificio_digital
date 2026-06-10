using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Usuarios;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Usuarios;

public sealed class UsuarioApiClient(HttpClient http) : IUsuarioApiClient
{
    public async Task<IReadOnlyList<UsuarioListItemDto>> ListAsync(CancellationToken cancellationToken = default) =>
        await http.GetFromJsonAsync<List<UsuarioListItemDto>>(Core.ApiRoutes.Usuarios.List, cancellationToken) ?? [];

    public async Task<UsuarioDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Usuarios.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UsuarioDetailDto>(cancellationToken);
    }

    public async Task<UsuarioApiResult> CreateAsync(
        CrearUsuarioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(Core.ApiRoutes.Usuarios.List, request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo crear el usuario.", cancellationToken);
    }

    public async Task<UsuarioApiResult> UpdateAsync(
        Guid id,
        ActualizarUsuarioRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync($"{Core.ApiRoutes.Usuarios.List}/{id}", request, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el usuario.", cancellationToken);
    }

    public async Task<UsuarioApiResult> DeletePermanenteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Usuarios.Permanente(id);
        var response = await http.DeleteAsync(url, cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el usuario.", cancellationToken);
    }

    private static async Task<UsuarioApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<UsuarioOperationResultDto>(cancellationToken);
                if (result is not null && !result.IsSuccess)
                    return UsuarioApiResult.Fail(string.IsNullOrWhiteSpace(result.Message)
                        ? fallbackMessage
                        : result.Message);

                return UsuarioApiResult.Ok(result?.UsuarioId, result?.Message ?? string.Empty);
            }
            catch
            {
                return UsuarioApiResult.Ok();
            }
        }

        return UsuarioApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<UsuarioOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
