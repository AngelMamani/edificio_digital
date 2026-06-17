using edificio_digital.Client.Ui;
using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Reservas.Reservas;

namespace edificio_digital.Client.Services.Reservas;

public sealed class ReservaListAdminService
{
    private readonly IReservaApiClient _api;
    private readonly UiAlertService _alerts;
    private List<ReservaListItemDto>? _reservas;
    private Action? _onStateChanged;

    public ReservaListAdminService(IReservaApiClient api, UiAlertService alerts)
    {
        _api = api;
        _alerts = alerts;
    }

    public IReadOnlyList<ReservaListItemDto>? Reservas => _reservas;
    public string? FiltroEstado { get; set; }
    public int PendientesCount => _reservas?.Count(x =>
        x.Estado.Equals(ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase)) ?? 0;

    public void Subscribe(Action onStateChanged) => _onStateChanged = onStateChanged;

    public async Task InitializeAsync() => await ReloadAsync();

    public async Task ReloadAsync()
    {
        try
        {
            _reservas = (await _api.ListAdminAsync(FiltroEstado)).ToList();
        }
        catch
        {
            _reservas = [];
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de reservas.");
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryAprobarAsync(ReservaListItemDto reserva) =>
        await CambiarEstadoAsync(reserva, ReservaEstados.Aprobada, "Reserva aprobada.");

    public async Task<bool> TryRechazarAsync(ReservaListItemDto reserva)
    {
        var confirmar = await _alerts.ConfirmAsync(
            "Rechazar reserva",
            $"¿Rechazar la solicitud de «{reserva.AmbienteNombre}»?");
        if (!confirmar) return false;

        return await CambiarEstadoAsync(reserva, ReservaEstados.Rechazada, "Reserva rechazada.");
    }

    private async Task<bool> CambiarEstadoAsync(
        ReservaListItemDto reserva,
        string nuevoEstado,
        string mensajeExito)
    {
        try
        {
            var result = await _api.CambiarEstadoAdminAsync(
                reserva.Id,
                new CambiarEstadoReservaRequestDto { Estado = nuevoEstado });

            if (!result.IsSuccess)
            {
                await _alerts.ToastErrorAsync(result.Message);
                return false;
            }

            await ReloadAsync();
            await _alerts.ToastSuccessAsync(mensajeExito);
            return true;
        }
        catch (Exception ex)
        {
            await _alerts.ToastErrorAsync(ex.Message);
            return false;
        }
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();
}
