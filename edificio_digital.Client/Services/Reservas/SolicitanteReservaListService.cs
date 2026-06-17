using edificio_digital.Client.Ui;
using edificio_digital.Models.Domain.Reservas.Reservas;
using edificio_digital.Models.Reservas.Reservas;

namespace edificio_digital.Client.Services.Reservas;

public sealed class SolicitanteReservaListService
{
    private readonly IReservaApiClient _api;
    private readonly UiAlertService _alerts;
    private List<ReservaListItemDto>? _reservas;
    private Action? _onStateChanged;

    public SolicitanteReservaListService(IReservaApiClient api, UiAlertService alerts)
    {
        _api = api;
        _alerts = alerts;
    }

    public IReadOnlyList<ReservaListItemDto>? Reservas => _reservas;

    public int PendientesCount => _reservas?.Count(x =>
        x.Estado.Equals(ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase)) ?? 0;

    public int AprobadasCount => _reservas?.Count(x =>
        x.Estado.Equals(ReservaEstados.Aprobada, StringComparison.OrdinalIgnoreCase)) ?? 0;

    public void Subscribe(Action onStateChanged) => _onStateChanged = onStateChanged;

    public async Task InitializeAsync() => await ReloadAsync();

    public async Task ReloadAsync()
    {
        try
        {
            _reservas = (await _api.ListMisReservasAsync()).ToList();
        }
        catch
        {
            _reservas = [];
            await _alerts.ToastErrorAsync("No se pudieron cargar tus reservas.");
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryCancelarAsync(ReservaListItemDto reserva)
    {
        var confirmar = await _alerts.ConfirmAsync(
            "Cancelar reserva",
            $"¿Cancelar la solicitud de «{reserva.AmbienteNombre}»?");
        if (!confirmar) return false;

        try
        {
            var result = await _api.CancelarAsync(reserva.Id);
            if (!result.IsSuccess)
            {
                await _alerts.ToastErrorAsync(result.Message);
                return false;
            }

            await ReloadAsync();
            await _alerts.ToastSuccessAsync("Reserva cancelada.");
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
