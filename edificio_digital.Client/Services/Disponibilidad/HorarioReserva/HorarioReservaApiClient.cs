using System.Net.Http.Json;
using edificio_digital.Models.Disponibilidad.HorarioReserva;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Disponibilidad.HorarioReserva;

public sealed class HorarioReservaApiClient(HttpClient http) : IHorarioReservaApiClient
{
    public Task<HorarioReservaConsultaDto?> ConsultarSolicitanteAsync(
        Guid ambienteId,
        DateOnly fecha,
        CancellationToken cancellationToken = default) =>
        ConsultarAsync(
            $"{Core.ApiRoutes.Solicitante.Ambientes.HorarioReserva(ambienteId)}?fecha={fecha:yyyy-MM-dd}",
            cancellationToken);

    public Task<HorarioReservaConsultaDto?> ConsultarAdminAsync(
        Guid ambienteId,
        DateOnly fecha,
        CancellationToken cancellationToken = default) =>
        ConsultarAsync(
            $"{Core.ApiRoutes.Disponibilidad.HorarioReserva.Consulta}?ambienteId={ambienteId}&fecha={fecha:yyyy-MM-dd}",
            cancellationToken);

    private async Task<HorarioReservaConsultaDto?> ConsultarAsync(string url, CancellationToken cancellationToken)
    {
        var response = await http.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<HorarioReservaConsultaDto>(cancellationToken);
    }
}
