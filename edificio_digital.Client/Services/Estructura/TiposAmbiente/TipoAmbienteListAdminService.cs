using edificio_digital.Models.Common;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.TiposAmbiente;

namespace edificio_digital.Client.Services.Estructura.TiposAmbiente;

public sealed class TipoAmbienteListAdminService : IDisposable
{
    private readonly ITipoAmbienteApiClient _api;
    private readonly TipoAmbienteListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private List<TipoAmbienteListItemDto>? _tipos;
    private Action? _onStateChanged;

    public TipoAmbienteListAdminService(
        ITipoAmbienteApiClient api,
        TipoAmbienteListRefreshNotifier notifier,
        UiAlertService alerts)
    {
        _api = api;
        _notifier = notifier;
        _alerts = alerts;
    }

    public IReadOnlyList<TipoAmbienteListItemDto>? Tipos => _tipos;

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByClave += OnRollbackOptimista;
        _notifier.ItemIdCommitted += OnItemIdCommitted;
        _notifier.RollbackUpdate += OnRollbackEdicion;
    }

    public async Task InitializeAsync()
    {
        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _tipos = cache;
            if (pendienteAdd is not null)
                AplicarAltaLocal(pendienteAdd);
            if (pendienteUpdate is not null)
                AplicarCambioLocal(pendienteUpdate);

            if (pendienteAdd is not null)
                _ = CompletarListadoConPendienteAsync(pendienteAdd);

            SincronizarCache();
            NotifyStateChanged();
            await RefrescarFlagsAmbientesDesdeApiAsync();
            return;
        }

        if (pendienteAdd is not null)
        {
            _tipos = [pendienteAdd];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsAmbientesDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _tipos = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteUpdate);
            NotifyStateChanged();
            await RefrescarFlagsAmbientesDesdeApiAsync();
            return;
        }

        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        try
        {
            _tipos = (await _api.ListAsync()).ToList();
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el catálogo de tipos de ambiente.");
            _tipos = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryEliminarAsync(TipoAmbienteListItemDto tipo)
    {
        if (tipo.TieneAmbientes)
        {
            await _alerts.ToastErrorAsync("Hay ambientes con este tipo. Reasígnelos o elimínelos primero.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync(
            $"«{EstructuraDisplayLabels.TipoCatalogo(tipo.Codigo, tipo.Nombre)}»");
        if (!confirmar || _tipos is null) return false;

        var indice = _tipos.FindIndex(x => x.Id == tipo.Id);
        if (indice < 0) return false;

        var respaldo = TipoAmbienteListItemMapper.Copiar(_tipos[indice]);
        _tipos.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Tipo de ambiente eliminado.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private void OnItemIdCommitted(string clave, Guid id)
    {
        var item = _tipos?.FirstOrDefault(x =>
            TipoAmbienteListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_tipos is null) return;
        _tipos.RemoveAll(x =>
            TipoAmbienteListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(TipoAmbienteListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task CompletarListadoConPendienteAsync(TipoAmbienteListItemDto referencia)
    {
        try
        {
            var desdeApi = (await _api.ListAsync()).ToList();
            FusionarListado(desdeApi, referencia);
            _tipos = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado.");
        }
    }

    private void FusionarListado(List<TipoAmbienteListItemDto> desdeApi, TipoAmbienteListItemDto referencia)
    {
        var clave = TipoAmbienteListItemMapper.Clave(referencia.Codigo);
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            TipoAmbienteListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));

        if (!yaExiste)
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                TipoAmbienteListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private void AplicarAltaLocal(TipoAmbienteListItemDto item)
    {
        _tipos ??= [];

        var clave = TipoAmbienteListItemMapper.Clave(item.Codigo);
        var indice = _tipos.FindIndex(x =>
            TipoAmbienteListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _tipos[indice] = item;
        else
            _tipos.Insert(0, item);
    }

    private void AplicarCambioLocal(TipoAmbienteListItemDto item)
    {
        _tipos ??= [];
        var indice = _tipos.FindIndex(x => x.Id == item.Id);

        if (indice >= 0)
            _tipos[indice] = item;
        else
            _tipos.Insert(0, item);
    }

    private void SincronizarCache()
    {
        if (_tipos is not null)
            _notifier.SetCachedList(_tipos);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirEliminacionAsync(TipoAmbienteListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DeletePermanenteAsync(respaldo.Id);
            if (result.IsSuccess)
                return;

            RestaurarFila(respaldo, indice);
            await _alerts.ToastErrorAsync(result.Message);
        }
        catch (Exception ex)
        {
            RestaurarFila(respaldo, indice);
            await _alerts.ToastErrorAsync(ex.Message);
        }
    }

    private void RestaurarFila(TipoAmbienteListItemDto respaldo, int indice)
    {
        if (_tipos is null) return;

        var pos = Math.Min(indice, _tipos.Count);
        _tipos.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task RefrescarFlagsAmbientesDesdeApiAsync()
    {
        if (_tipos is null || _tipos.Count == 0) return;

        try
        {
            var fromApi = (await _api.ListAsync()).ToDictionary(x => x.Id);
            foreach (var t in _tipos)
            {
                if (fromApi.TryGetValue(t.Id, out var api))
                    t.TieneAmbientes = api.TieneAmbientes;
            }

            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // Sin bloquear el listado.
        }
    }

    public void Dispose()
    {
        _notifier.RollbackByClave -= OnRollbackOptimista;
        _notifier.ItemIdCommitted -= OnItemIdCommitted;
        _notifier.RollbackUpdate -= OnRollbackEdicion;
    }
}
