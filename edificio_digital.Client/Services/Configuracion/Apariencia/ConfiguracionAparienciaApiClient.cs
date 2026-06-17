using System.Net.Http.Json;
using edificio_digital.Models.Configuracion.Apariencia;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Configuracion.Apariencia;

public sealed class ConfiguracionAparienciaApiClient(HttpClient http) : IConfiguracionAparienciaApiClient
{
    public Task<ConfiguracionAparienciaDto?> GetPublicAsync(CancellationToken cancellationToken = default) =>
        http.GetFromJsonAsync<ConfiguracionAparienciaDto>(
            Core.ApiRoutes.Publico.Configuracion.Apariencia,
            cancellationToken);

    public async Task<ConfiguracionAparienciaOperationResultDto> GuardarAsync(
        GuardarConfiguracionAparienciaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync(
            Core.ApiRoutes.Configuracion.Apariencia.Group,
            request,
            cancellationToken);
        return await ReadResultAsync(response, "No se pudo guardar la apariencia.", cancellationToken);
    }

    public async Task<ConfiguracionAparienciaOperationResultDto> RestablecerAsync(
        CancellationToken cancellationToken = default)
    {
        var url = $"{Core.ApiRoutes.Configuracion.Apariencia.Group}/restablecer";
        var response = await http.PostAsync(url, null, cancellationToken);
        return await ReadResultAsync(response, "No se pudo restablecer la apariencia.", cancellationToken);
    }

    private static async Task<ConfiguracionAparienciaOperationResultDto> ReadResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<ConfiguracionAparienciaOperationResultDto>(
                cancellationToken);
            if (result is not null)
            {
                if (!response.IsSuccessStatusCode && result.IsSuccess)
                    result.IsSuccess = false;
                if (!response.IsSuccessStatusCode && string.IsNullOrWhiteSpace(result.Message))
                    result.Message = $"{fallbackMessage} ({(int)response.StatusCode}).";
                return result;
            }
        }
        catch { }

        return new ConfiguracionAparienciaOperationResultDto
        {
            IsSuccess = response.IsSuccessStatusCode,
            Message = response.IsSuccessStatusCode
                ? string.Empty
                : $"{fallbackMessage} ({(int)response.StatusCode})."
        };
    }
}
