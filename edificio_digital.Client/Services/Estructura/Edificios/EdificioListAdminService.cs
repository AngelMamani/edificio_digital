using edificio_digital.Models.Common;
using edificio_digital.Client.Services.Estructura.Sedes;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Client.Services.Estructura.Edificios;

public sealed class EdificioListAdminService : IDisposable
{
    private readonly IEdificioApiClient _api;
    private readonly ISedeApiClient _sedeApi;
    private readonly EdificioListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private readonly SedeListRefreshNotifier _sedeNotifier;
    private List<EdificioListItemDto>? _edificios;
    private IReadOnlyList<SedeListItemDto> _sedes = [];
    private Action? _onStateChanged;

    public EdificioListAdminService(
        IEdificioApiClient api,
        ISedeApiClient sedeApi,
        EdificioListRefreshNotifier notifier,
        UiAlertService alerts,
        SedeListRefreshNotifier sedeNotifier)
    {
        _api = api;
        _sedeApi = sedeApi;
        _notifier = notifier;
        _alerts = alerts;
        _sedeNotifier = sedeNotifier;
    }

    public IReadOnlyList<EdificioListItemDto>? Edificios => _edificios;
    public IReadOnlyList<SedeListItemDto> Sedes => _sedes;
    public Guid? SedeFiltroId { get; set; }
    public bool SoloActivos { get; set; }
    public int ActivosCount => _edificios?.Count(x => x.Activo) ?? 0;

    public string ResolverNombreSede(Guid sedeId)
    {
        var s = _sedes.FirstOrDefault(x => x.Id == sedeId);
        return s is null ? "—" : EstructuraDisplayLabels.Sede(s.Codigo, s.Nombre);
    }

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByClave += OnRollbackOptimista;
        _notifier.ItemIdCommitted += OnItemIdCommitted;
        _notifier.RollbackUpdate += OnRollbackEdicion;
        _notifier.EdificioReferenciasRevisar += OnEdificioReferenciasRevisar;
    }

    public async Task InitializeAsync()
    {
        await CargarSedesAsync();

        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _edificios = cache;
            if (pendienteAdd is not null)
                AplicarAltaLocal(pendienteAdd);
            if (pendienteUpdate is not null)
                AplicarCambioLocal(pendienteUpdate);

            if (pendienteAdd is not null)
                _ = CompletarListadoConPendienteAsync(pendienteAdd);

            SincronizarCache();
            NotifyStateChanged();
            await RefrescarFlagsPisosDesdeApiAsync();
            return;
        }

        if (pendienteAdd is not null)
        {
            _edificios = DebeMostrar(pendienteAdd) ? [pendienteAdd] : [];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsPisosDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _edificios = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteUpdate);
            NotifyStateChanged();
            await RefrescarFlagsPisosDesdeApiAsync();
            return;
        }

        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        await CargarSedesAsync();

        try
        {
            _edificios = (await _api.ListAsync(SedeFiltroId, SoloActivos)).ToList();
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de edificios.");
            _edificios = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public void ActivarOptimista(EdificioListItemDto edificio)
    {
        if (_edificios is null) return;

        var indice = _edificios.FindIndex(x => x.Id == edificio.Id);
        if (indice < 0) return;

        var respaldo = EdificioListItemMapper.Copiar(_edificios[indice]);
        _edificios[indice].Activo = true;
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Edificio activado.");
        _ = PersistirActivacionAsync(respaldo, indice);
    }

    public async Task<bool> TryDesactivarAsync(EdificioListItemDto edificio)
    {
        var confirmar = await _alerts.ConfirmDesactivarAsync(
            $"el edificio «{edificio.Nombre}»",
            "Los pisos y ambientes vinculados no se eliminan.");

        if (!confirmar || _edificios is null) return false;

        var indice = _edificios.FindIndex(x => x.Id == edificio.Id);
        if (indice < 0) return false;

        var respaldo = EdificioListItemMapper.Copiar(_edificios[indice]);

        if (SoloActivos)
            _edificios.RemoveAt(indice);
        else
            _edificios[indice].Activo = false;

        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Edificio desactivado.");
        _ = PersistirDesactivacionAsync(respaldo, indice);
        return true;
    }

    public async Task<bool> TryEliminarPermanenteAsync(EdificioListItemDto edificio)
    {
        if (edificio.TieneAmbientes)
        {
            await _alerts.ToastErrorAsync(
                "No se puede eliminar el edificio: tiene ambientes en sus pisos. Elimine los ambientes primero.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync(
            edificio.TienePisos
                ? $"El edificio «{edificio.Nombre}» y sus {edificio.TotalPisos} piso(s) automáticos"
                : $"El edificio «{edificio.Nombre}»");
        if (!confirmar || _edificios is null) return false;

        var indice = _edificios.FindIndex(x => x.Id == edificio.Id);
        if (indice < 0) return false;

        var respaldo = EdificioListItemMapper.Copiar(_edificios[indice]);
        _edificios.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Edificio eliminado.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private async Task CargarSedesAsync()
    {
        try
        {
            _sedes = await _sedeApi.ListAsync(soloActivas: false);
        }
        catch
        {
            _sedes = [];
        }
    }

    private void OnItemIdCommitted(string clave, Guid id)
    {
        var item = _edificios?.FirstOrDefault(x =>
            EdificioListItemMapper.Clave(x.SedeId, x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_edificios is null) return;
        _edificios.RemoveAll(x =>
            EdificioListItemMapper.Clave(x.SedeId, x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(EdificioListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task CompletarListadoConPendienteAsync(EdificioListItemDto referencia)
    {
        try
        {
            var desdeApi = (await _api.ListAsync(SedeFiltroId, SoloActivos)).ToList();
            FusionarListado(desdeApi, referencia);
            _edificios = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado de edificios.");
        }
    }

    private void FusionarListado(List<EdificioListItemDto> desdeApi, EdificioListItemDto referencia)
    {
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            EdificioListItemMapper.Clave(x.SedeId, x.Codigo)
                .Equals(EdificioListItemMapper.Clave(referencia.SedeId, referencia.Codigo), StringComparison.OrdinalIgnoreCase));

        if (!yaExiste && DebeMostrar(referencia))
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                EdificioListItemMapper.Clave(x.SedeId, x.Codigo)
                    .Equals(EdificioListItemMapper.Clave(referencia.SedeId, referencia.Codigo), StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private bool DebeMostrar(EdificioListItemDto item)
    {
        if (SoloActivos && !item.Activo) return false;
        if (SedeFiltroId.HasValue && item.SedeId != SedeFiltroId.Value) return false;
        return true;
    }

    private void AplicarAltaLocal(EdificioListItemDto item)
    {
        _edificios ??= [];
        if (!DebeMostrar(item)) return;

        var indice = _edificios.FindIndex(x =>
            EdificioListItemMapper.Clave(x.SedeId, x.Codigo)
                .Equals(EdificioListItemMapper.Clave(item.SedeId, item.Codigo), StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _edificios[indice] = item;
        else
            _edificios.Insert(0, item);
    }

    private void AplicarCambioLocal(EdificioListItemDto item)
    {
        _edificios ??= [];
        var indice = _edificios.FindIndex(x => x.Id == item.Id);

        if (!DebeMostrar(item))
        {
            if (indice >= 0)
                _edificios.RemoveAt(indice);
            return;
        }

        if (indice >= 0)
            _edificios[indice] = item;
        else
            _edificios.Insert(0, item);
    }

    private void SincronizarCache()
    {
        if (_edificios is not null)
            _notifier.SetCachedList(_edificios);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirActivacionAsync(EdificioListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.ActivarAsync(respaldo.Id, respaldo);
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

    private async Task PersistirDesactivacionAsync(EdificioListItemDto respaldo, int indice)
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

    private async Task PersistirEliminacionAsync(EdificioListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DeletePermanenteAsync(respaldo.Id);
            if (result.IsSuccess)
            {
                _sedeNotifier.SolicitarRevisarReferenciasSede(respaldo.SedeId);
                return;
            }

            RestaurarFila(respaldo, indice);
            await _alerts.ToastErrorAsync(result.Message);
        }
        catch (Exception ex)
        {
            RestaurarFila(respaldo, indice);
            await _alerts.ToastErrorAsync(ex.Message);
        }
    }

    private void RestaurarFila(EdificioListItemDto respaldo, int indice)
    {
        if (_edificios is null) return;

        var pos = Math.Min(indice, _edificios.Count);
        _edificios.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    private void RevertirCambioActivo(EdificioListItemDto respaldo, int indice)
    {
        if (_edificios is null) return;

        if (SoloActivos && respaldo.Activo)
        {
            var pos = Math.Min(indice, _edificios.Count);
            _edificios.Insert(pos, EdificioListItemMapper.Copiar(respaldo));
        }
        else if (indice < _edificios.Count && _edificios[indice].Id == respaldo.Id)
            _edificios[indice] = EdificioListItemMapper.Copiar(respaldo);
        else
        {
            var pos = _edificios.FindIndex(x => x.Id == respaldo.Id);
            if (pos < 0)
            {
                pos = Math.Min(indice, _edificios.Count);
                _edificios.Insert(pos, EdificioListItemMapper.Copiar(respaldo));
            }
            else
                _edificios[pos] = EdificioListItemMapper.Copiar(respaldo);
        }

        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnEdificioReferenciasRevisar(Guid edificioId) => _ = RevisarTienePisosEdificioAsync(edificioId);

    private async Task RevisarTienePisosEdificioAsync(Guid edificioId)
    {
        if (_edificios is null) return;

        var item = _edificios.FirstOrDefault(x => x.Id == edificioId);
        if (item is null) return;

        try
        {
            var fromApi = (await _api.ListAsync(SedeFiltroId, soloActivos: false))
                .FirstOrDefault(x => x.Id == edificioId);
            if (fromApi is null) return;

            item.TienePisos = fromApi.TienePisos;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // Sin bloquear la UI de pisos.
        }
    }

    private async Task RefrescarFlagsPisosDesdeApiAsync()
    {
        if (_edificios is null || _edificios.Count == 0) return;

        try
        {
            var fromApi = (await _api.ListAsync(SedeFiltroId, SoloActivos)).ToDictionary(x => x.Id);
            foreach (var e in _edificios)
            {
                if (fromApi.TryGetValue(e.Id, out var api))
                    e.TienePisos = api.TienePisos;
            }

            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // No bloquear el listado si falla el merge de flags.
        }
    }

    public void Dispose()
    {
        _notifier.RollbackByClave -= OnRollbackOptimista;
        _notifier.ItemIdCommitted -= OnItemIdCommitted;
        _notifier.RollbackUpdate -= OnRollbackEdicion;
        _notifier.EdificioReferenciasRevisar -= OnEdificioReferenciasRevisar;
    }
}
