using System.Net;
using System.Net.Http.Json;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;

public sealed class FranjaHorariaApiClient(HttpClient http) : IFranjaHorariaApiClient
{
    public async Task<IReadOnlyList<FranjaHorariaListItemDto>> ListAsync(
        int? diaSemana = null,
        CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Disponibilidad.FranjasHorarias.List;
        if (diaSemana is int dia)
            url += $"?diaSemana={dia}";

        return await http.GetFromJsonAsync<List<FranjaHorariaListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<FranjaHorariaDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync($"{Core.ApiRoutes.Disponibilidad.FranjasHorarias.List}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<FranjaHorariaDetailDto>(cancellationToken);
    }

    public async Task<FranjaHorariaApiResult> CreateAsync(
        CrearFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PostAsJsonAsync(
            Core.ApiRoutes.Disponibilidad.FranjasHorarias.List,
            request,
            cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo guardar el horario.", cancellationToken);
    }

    public async Task<FranjaHorariaApiResult> UpdateAsync(
        Guid id,
        ActualizarFranjaHorariaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await http.PutAsJsonAsync(
            $"{Core.ApiRoutes.Disponibilidad.FranjasHorarias.List}/{id}",
            request,
            cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo actualizar el horario.", cancellationToken);
    }

    public async Task<FranjaHorariaApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await http.DeleteAsync(
            $"{Core.ApiRoutes.Disponibilidad.FranjasHorarias.List}/{id}",
            cancellationToken);
        return await MapMutationResultAsync(response, "No se pudo eliminar el horario.", cancellationToken);
    }

    private static async Task<FranjaHorariaApiResult> MapMutationResultAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                var result = await response.Content.ReadFromJsonAsync<FranjaHorariaOperationResultDto>(cancellationToken);
                return FranjaHorariaApiResult.Ok(result?.FranjaHorariaId, result?.Message ?? string.Empty);
            }
            catch
            {
                return FranjaHorariaApiResult.Ok();
            }
        }

        return FranjaHorariaApiResult.Fail(await ReadErrorMessageAsync(response, fallbackMessage, cancellationToken));
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        string fallbackMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<FranjaHorariaOperationResultDto>(cancellationToken);
            if (!string.IsNullOrWhiteSpace(result?.Message))
                return result.Message;
        }
        catch { }

        try
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (body.Contains("Ya existe", StringComparison.OrdinalIgnoreCase))
                return "Ya existe ese día y horario de reserva.";
        }
        catch { }

        return $"{fallbackMessage} ({(int)response.StatusCode}).";
    }
}
