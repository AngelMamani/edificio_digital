using edificio_digital.Models.Common;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.TiposEquipo;

namespace edificio_digital.Client.Services.Estructura.TiposEquipo;

public sealed class TipoEquipoListAdminService : IDisposable
{
    private readonly ITipoEquipoApiClient _api;
    private readonly TipoEquipoListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private List<TipoEquipoListItemDto>? _tipos;
    private Action? _onStateChanged;

    public TipoEquipoListAdminService(
        ITipoEquipoApiClient api,
        TipoEquipoListRefreshNotifier notifier,
        UiAlertService alerts)
    {
        _api = api;
        _notifier = notifier;
        _alerts = alerts;
    }

    public IReadOnlyList<TipoEquipoListItemDto>? Tipos => _tipos;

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
            await RefrescarFlagsUsoDesdeApiAsync();
            return;
        }

        if (pendienteAdd is not null)
        {
            _tipos = [pendienteAdd];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsUsoDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _tipos = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteUpdate);
            NotifyStateChanged();
            await RefrescarFlagsUsoDesdeApiAsync();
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
            await _alerts.ToastErrorAsync("No se pudo cargar el catálogo de tipos de equipo.");
            _tipos = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryEliminarAsync(TipoEquipoListItemDto tipo)
    {
        if (tipo.TieneAmbientes)
        {
            await _alerts.ToastErrorAsync("Hay ambientes con este equipamiento. Quítelo del inventario primero.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync(
            $"«{EstructuraDisplayLabels.TipoCatalogo(tipo.Codigo, tipo.Nombre)}»");
        if (!confirmar || _tipos is null) return false;

        var indice = _tipos.FindIndex(x => x.Id == tipo.Id);
        if (indice < 0) return false;

        var respaldo = TipoEquipoListItemMapper.Copiar(_tipos[indice]);
        _tipos.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Tipo de equipo eliminado.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private void OnItemIdCommitted(string clave, Guid id)
    {
        var item = _tipos?.FirstOrDefault(x =>
            TipoEquipoListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_tipos is null) return;
        _tipos.RemoveAll(x =>
            TipoEquipoListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(TipoEquipoListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task CompletarListadoConPendienteAsync(TipoEquipoListItemDto referencia)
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

    private static void FusionarListado(List<TipoEquipoListItemDto> desdeApi, TipoEquipoListItemDto referencia)
    {
        var clave = TipoEquipoListItemMapper.Clave(referencia.Codigo);
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            TipoEquipoListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));

        if (!yaExiste)
            desdeApi.Insert(0, referencia);
        else
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                TipoEquipoListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private void AplicarAltaLocal(TipoEquipoListItemDto item)
    {
        _tipos ??= [];

        var clave = TipoEquipoListItemMapper.Clave(item.Codigo);
        var indice = _tipos.FindIndex(x =>
            TipoEquipoListItemMapper.Clave(x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _tipos[indice] = item;
        else
            _tipos.Insert(0, item);
    }

    private void AplicarCambioLocal(TipoEquipoListItemDto item)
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

    private async Task PersistirEliminacionAsync(TipoEquipoListItemDto respaldo, int indice)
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

    private void RestaurarFila(TipoEquipoListItemDto respaldo, int indice)
    {
        if (_tipos is null) return;

        var pos = Math.Min(indice, _tipos.Count);
        _tipos.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task RefrescarFlagsUsoDesdeApiAsync()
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
