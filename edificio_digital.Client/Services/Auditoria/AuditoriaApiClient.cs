using System.Net.Http.Json;
using edificio_digital.Models.Auditoria;
using edificio_digital.Models.Auditoria.BitacoraAuditoria;
using edificio_digital.Models.Auditoria.HistorialLogin;
using Core = edificio_digital.Models.Common.AppConstants;

namespace edificio_digital.Client.Services.Auditoria;

public sealed class AuditoriaApiClient(HttpClient http) : IAuditoriaApiClient
{
    public async Task<IReadOnlyList<AuditoriaCatalogoCambioDto>> ListCatalogoAsync(
        CancellationToken cancellationToken = default) =>
        await http.GetFromJsonAsync<List<AuditoriaCatalogoCambioDto>>(
            Core.ApiRoutes.Auditoria.Catalogo.List,
            cancellationToken) ?? [];

    public async Task<IReadOnlyList<BitacoraAuditoriaListItemDto>> ListBitacoraAsync(
        string? tabla = null,
        CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Auditoria.Bitacora.List;
        if (!string.IsNullOrWhiteSpace(tabla))
            url += $"?tabla={Uri.EscapeDataString(tabla)}";

        return await http.GetFromJsonAsync<List<BitacoraAuditoriaListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<BitacoraAuditoriaDetailDto?> GetBitacoraByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync(
            $"{Core.ApiRoutes.Auditoria.Bitacora.List}/{id}",
            cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BitacoraAuditoriaDetailDto>(cancellationToken);
    }

    public async Task<IReadOnlyList<HistorialLoginListItemDto>> ListHistorialLoginAsync(
        bool? exitoso = null,
        CancellationToken cancellationToken = default)
    {
        var url = Core.ApiRoutes.Auditoria.HistorialLogin.List;
        if (exitoso.HasValue)
            url += $"?exitoso={exitoso.Value.ToString().ToLowerInvariant()}";

        return await http.GetFromJsonAsync<List<HistorialLoginListItemDto>>(url, cancellationToken) ?? [];
    }

    public async Task<HistorialLoginDetailDto?> GetHistorialLoginByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var response = await http.GetAsync(
            $"{Core.ApiRoutes.Auditoria.HistorialLogin.List}/{id}",
            cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<HistorialLoginDetailDto>(cancellationToken);
    }
}
