using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Client.Services.Estructura.Sedes;

public sealed class SedeListAdminService : IDisposable
{
    private readonly ISedeApiClient _api;
    private readonly SedeListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private List<SedeListItemDto>? _sedes;
    private Action? _onStateChanged;

    public SedeListAdminService(
        ISedeApiClient api,
        SedeListRefreshNotifier notifier,
        UiAlertService alerts)
    {
        _api = api;
        _notifier = notifier;
        _alerts = alerts;
    }

    public IReadOnlyList<SedeListItemDto>? Sedes => _sedes;
    public bool SoloActivas { get; set; }
    public int ActivasCount => _sedes?.Count(x => x.Activo) ?? 0;

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByCodigo += OnRollbackOptimista;
        _notifier.ItemIdCommitted += OnItemIdCommitted;
        _notifier.RollbackUpdate += OnRollbackEdicion;
        _notifier.SedeConEdificiosMarcada += OnSedeConEdificiosMarcada;
        _notifier.SedeReferenciasRevisar += OnSedeReferenciasRevisar;
    }

    public async Task InitializeAsync()
    {
        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _sedes = cache;
            if (pendienteAdd is not null)
                AplicarAltaLocal(pendienteAdd);
            if (pendienteUpdate is not null)
                AplicarCambioLocal(pendienteUpdate);

            if (pendienteAdd is not null)
                _ = CompletarListadoConPendienteAsync(pendienteAdd);

            SincronizarCache();
            NotifyStateChanged();
            await RefrescarFlagsEdificiosDesdeApiAsync();
            return;
        }

        if (pendienteAdd is not null)
        {
            _sedes = SoloActivas && !pendienteAdd.Activo ? [] : [pendienteAdd];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsEdificiosDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _sedes = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteUpdate);
            NotifyStateChanged();
            await RefrescarFlagsEdificiosDesdeApiAsync();
            return;
        }

        await ReloadAsync();
    }

    private async Task RefrescarFlagsEdificiosDesdeApiAsync()
    {
        if (_sedes is null || _sedes.Count == 0) return;

        try
        {
            var fromApi = (await _api.ListAsync(SoloActivas)).ToDictionary(x => x.Id);
            foreach (var s in _sedes)
            {
                if (fromApi.TryGetValue(s.Id, out var api))
                    s.TieneEdificios = api.TieneEdificios;
            }

            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // No bloquear el listado si falla el merge de flags.
        }
    }

    public async Task ReloadAsync()
    {
        try
        {
            _sedes = (await _api.ListAsync(SoloActivas)).ToList();
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de sedes.");
            _sedes = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public void ActivarOptimista(SedeListItemDto sede)
    {
        if (_sedes is null) return;

        var indice = _sedes.FindIndex(x => x.Id == sede.Id);
        if (indice < 0) return;

        var respaldo = SedeListItemMapper.Copiar(_sedes[indice]);
        _sedes[indice].Activo = true;
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Sede activada.");
        _ = PersistirActivacionAsync(respaldo, indice);
    }

    public async Task<bool> TryDesactivarAsync(SedeListItemDto sede)
    {
        var confirmar = await _alerts.ConfirmDesactivarAsync(
            $"la sede «{sede.Nombre}»",
            "Los edificios y dependencias vinculados no se eliminan.");

        if (!confirmar || _sedes is null) return false;

        var indice = _sedes.FindIndex(x => x.Id == sede.Id);
        if (indice < 0) return false;

        var respaldo = SedeListItemMapper.Copiar(_sedes[indice]);

        if (SoloActivas)
            _sedes.RemoveAt(indice);
        else
            _sedes[indice].Activo = false;

        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Sede desactivada.");
        _ = PersistirDesactivacionAsync(respaldo, indice);
        return true;
    }

    public async Task<bool> TryEliminarPermanenteAsync(SedeListItemDto sede)
    {
        if (sede.TieneEdificios)
        {
            await _alerts.ToastErrorAsync(
                "No se puede eliminar la sede: tiene edificios registrados. Elimine los edificios primero.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync($"La sede «{sede.Nombre}»");
        if (!confirmar || _sedes is null) return false;

        var indice = _sedes.FindIndex(x => x.Id == sede.Id);
        if (indice < 0) return false;

        var respaldo = SedeListItemMapper.Copiar(_sedes[indice]);
        _sedes.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Sede eliminada.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private void OnItemIdCommitted(string codigo, Guid id)
    {
        var item = _sedes?.FirstOrDefault(x =>
            x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string codigo)
    {
        if (_sedes is null) return;
        _sedes.RemoveAll(x => x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(SedeListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnSedeConEdificiosMarcada(Guid sedeId)
    {
        if (_sedes is null) return;

        var item = _sedes.FirstOrDefault(x => x.Id == sedeId);
        if (item is null) return;

        item.TieneEdificios = true;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnSedeReferenciasRevisar(Guid sedeId) => _ = RevisarTieneEdificiosSedeAsync(sedeId);

    private async Task RevisarTieneEdificiosSedeAsync(Guid sedeId)
    {
        if (_sedes is null) return;

        var item = _sedes.FirstOrDefault(x => x.Id == sedeId);
        if (item is null) return;

        try
        {
            var fromApi = (await _api.ListAsync(soloActivas: false))
                .FirstOrDefault(x => x.Id == sedeId);
            if (fromApi is null) return;

            item.TieneEdificios = fromApi.TieneEdificios;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // Sin bloquear la UI de edificios.
        }
    }

    private async Task CompletarListadoConPendienteAsync(SedeListItemDto referencia)
    {
        try
        {
            var desdeApi = (await _api.ListAsync(SoloActivas)).ToList();
            FusionarListado(desdeApi, referencia);
            _sedes = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado de sedes.");
        }
    }

    private void FusionarListado(List<SedeListItemDto> desdeApi, SedeListItemDto referencia)
    {
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            x.Codigo.Equals(referencia.Codigo, StringComparison.OrdinalIgnoreCase));

        if (!yaExiste && (!SoloActivas || referencia.Activo))
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                x.Codigo.Equals(referencia.Codigo, StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private void AplicarAltaLocal(SedeListItemDto item)
    {
        _sedes ??= [];
        if (SoloActivas && !item.Activo) return;

        var indice = _sedes.FindIndex(x =>
            x.Codigo.Equals(item.Codigo, StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _sedes[indice] = item;
        else
            _sedes.Insert(0, item);
    }

    private void AplicarCambioLocal(SedeListItemDto item)
    {
        _sedes ??= [];
        var indice = _sedes.FindIndex(x => x.Id == item.Id);

        if (SoloActivas && !item.Activo)
        {
            if (indice >= 0)
                _sedes.RemoveAt(indice);
            return;
        }

        if (indice >= 0)
            _sedes[indice] = item;
        else
            _sedes.Insert(0, item);
    }

    private void SincronizarCache()
    {
        if (_sedes is not null)
            _notifier.SetCachedList(_sedes);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirActivacionAsync(SedeListItemDto respaldo, int indice)
    {
        var result = await _api.ActivarAsync(respaldo.Id, respaldo);
        if (result.IsSuccess) return;

        RevertirCambioActivo(respaldo, indice);
        await _alerts.ToastErrorAsync(result.Message);
    }

    private async Task PersistirDesactivacionAsync(SedeListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DesactivarAsync(respaldo.Id);
            if (result.IsSuccess) return;

            RevertirCambioActivo(respaldo, indice);
            await _alerts.ToastErrorAsync(result.Message);
        }
        catch (Exception ex)
        {
            RevertirCambioActivo(respaldo, indice);
            await _alerts.ToastErrorAsync(ex.Message);
        }
    }

    private async Task PersistirEliminacionAsync(SedeListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DeletePermanenteAsync(respaldo.Id);
            if (result.IsSuccess) return;

            RestaurarFila(respaldo, indice);
            await _alerts.ToastErrorAsync(result.Message);
        }
        catch (Exception ex)
        {
            RestaurarFila(respaldo, indice);
            await _alerts.ToastErrorAsync(ex.Message);
        }
    }

    private void RevertirCambioActivo(SedeListItemDto respaldo, int indice)
    {
        if (_sedes is null) return;

        if (SoloActivas && respaldo.Activo)
        {
            var pos = Math.Min(indice, _sedes.Count);
            _sedes.Insert(pos, SedeListItemMapper.Copiar(respaldo));
        }
        else if (indice < _sedes.Count && _sedes[indice].Id == respaldo.Id)
            _sedes[indice] = SedeListItemMapper.Copiar(respaldo);
        else
        {
            var pos = _sedes.FindIndex(x => x.Id == respaldo.Id);
            if (pos < 0)
            {
                pos = Math.Min(indice, _sedes.Count);
                _sedes.Insert(pos, SedeListItemMapper.Copiar(respaldo));
            }
            else
                _sedes[pos] = SedeListItemMapper.Copiar(respaldo);
        }

        SincronizarCache();
        NotifyStateChanged();
    }

    private void RestaurarFila(SedeListItemDto respaldo, int indice)
    {
        if (_sedes is null) return;

        var pos = Math.Min(indice, _sedes.Count);
        _sedes.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    public void Dispose()
    {
        _notifier.RollbackByCodigo -= OnRollbackOptimista;
        _notifier.ItemIdCommitted -= OnItemIdCommitted;
        _notifier.RollbackUpdate -= OnRollbackEdicion;
        _notifier.SedeConEdificiosMarcada -= OnSedeConEdificiosMarcada;
        _notifier.SedeReferenciasRevisar -= OnSedeReferenciasRevisar;
    }
}
