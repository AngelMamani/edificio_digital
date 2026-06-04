using edificio_digital.Models.Common;
using edificio_digital.Client.Services.Estructura.Sedes;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.Dependencias;
using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Client.Services.Estructura.Dependencias;

public sealed class DependenciaListAdminService : IDisposable
{
    private readonly IDependenciaApiClient _api;
    private readonly ISedeApiClient _sedeApi;
    private readonly DependenciaListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private List<DependenciaListItemDto>? _dependencias;
    private IReadOnlyList<SedeListItemDto> _sedes = [];
    private Action? _onStateChanged;

    public DependenciaListAdminService(
        IDependenciaApiClient api,
        ISedeApiClient sedeApi,
        DependenciaListRefreshNotifier notifier,
        UiAlertService alerts)
    {
        _api = api;
        _sedeApi = sedeApi;
        _notifier = notifier;
        _alerts = alerts;
    }

    public IReadOnlyList<DependenciaListItemDto>? Dependencias => _dependencias;
    public IReadOnlyList<SedeListItemDto> Sedes => _sedes;
    public Guid? SedeFiltroId { get; set; }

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
        _notifier.DependenciaReferenciasRevisar += OnDependenciaReferenciasRevisar;
    }

    public async Task InitializeAsync()
    {
        await CargarSedesAsync();

        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _dependencias = cache;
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
            _dependencias = DebeMostrar(pendienteAdd) ? [pendienteAdd] : [];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsAmbientesDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _dependencias = [];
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
        await CargarSedesAsync();

        try
        {
            _dependencias = (await _api.ListAsync(SedeFiltroId, soloActivas: true)).ToList();
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de dependencias.");
            _dependencias = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryEliminarAsync(DependenciaListItemDto dependencia)
    {
        if (dependencia.TieneAmbientes)
        {
            await _alerts.ToastErrorAsync("Tiene ambientes. Elimínelos primero.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync(
            $"«{EstructuraDisplayLabels.Dependencia(dependencia.Codigo, dependencia.Nombre)}»");
        if (!confirmar || _dependencias is null) return false;

        var indice = _dependencias.FindIndex(x => x.Id == dependencia.Id);
        if (indice < 0) return false;

        var respaldo = DependenciaListItemMapper.Copiar(_dependencias[indice]);
        _dependencias.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Dependencia eliminada.");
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
        var item = _dependencias?.FirstOrDefault(x =>
            DependenciaListItemMapper.Clave(x.SedeId, x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_dependencias is null) return;
        _dependencias.RemoveAll(x =>
            DependenciaListItemMapper.Clave(x.SedeId, x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(DependenciaListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task CompletarListadoConPendienteAsync(DependenciaListItemDto referencia)
    {
        try
        {
            var desdeApi = (await _api.ListAsync(SedeFiltroId, soloActivas: true)).ToList();
            FusionarListado(desdeApi, referencia);
            _dependencias = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado.");
        }
    }

    private void FusionarListado(List<DependenciaListItemDto> desdeApi, DependenciaListItemDto referencia)
    {
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            DependenciaListItemMapper.Clave(x.SedeId, x.Codigo)
                .Equals(DependenciaListItemMapper.Clave(referencia.SedeId, referencia.Codigo), StringComparison.OrdinalIgnoreCase));

        if (!yaExiste && DebeMostrar(referencia))
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                DependenciaListItemMapper.Clave(x.SedeId, x.Codigo)
                    .Equals(DependenciaListItemMapper.Clave(referencia.SedeId, referencia.Codigo), StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private static bool DebeMostrar(DependenciaListItemDto item, Guid? sedeFiltroId) =>
        !sedeFiltroId.HasValue || item.SedeId == sedeFiltroId.Value;

    private bool DebeMostrar(DependenciaListItemDto item) => DebeMostrar(item, SedeFiltroId);

    private void AplicarAltaLocal(DependenciaListItemDto item)
    {
        _dependencias ??= [];
        if (!DebeMostrar(item)) return;

        var indice = _dependencias.FindIndex(x =>
            DependenciaListItemMapper.Clave(x.SedeId, x.Codigo)
                .Equals(DependenciaListItemMapper.Clave(item.SedeId, item.Codigo), StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _dependencias[indice] = item;
        else
            _dependencias.Insert(0, item);
    }

    private void AplicarCambioLocal(DependenciaListItemDto item)
    {
        _dependencias ??= [];
        var indice = _dependencias.FindIndex(x => x.Id == item.Id);

        if (!DebeMostrar(item))
        {
            if (indice >= 0)
                _dependencias.RemoveAt(indice);
            return;
        }

        if (indice >= 0)
            _dependencias[indice] = item;
        else
            _dependencias.Insert(0, item);
    }

    private void SincronizarCache()
    {
        if (_dependencias is not null)
            _notifier.SetCachedList(_dependencias);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirEliminacionAsync(DependenciaListItemDto respaldo, int indice)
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

    private void RestaurarFila(DependenciaListItemDto respaldo, int indice)
    {
        if (_dependencias is null) return;

        var pos = Math.Min(indice, _dependencias.Count);
        _dependencias.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task RefrescarFlagsAmbientesDesdeApiAsync()
    {
        if (_dependencias is null || _dependencias.Count == 0) return;

        try
        {
            var fromApi = (await _api.ListAsync(SedeFiltroId, soloActivas: true)).ToDictionary(x => x.Id);
            foreach (var d in _dependencias)
            {
                if (fromApi.TryGetValue(d.Id, out var api))
                    d.TieneAmbientes = api.TieneAmbientes;
            }

            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // Sin bloquear el listado.
        }
    }

    private void OnDependenciaReferenciasRevisar(Guid dependenciaId) =>
        _ = RevisarTieneAmbientesDependenciaAsync(dependenciaId);

    private async Task RevisarTieneAmbientesDependenciaAsync(Guid dependenciaId)
    {
        if (_dependencias is null) return;

        var item = _dependencias.FirstOrDefault(x => x.Id == dependenciaId);
        if (item is null) return;

        try
        {
            var fromApi = (await _api.ListAsync(SedeFiltroId, soloActivas: false))
                .FirstOrDefault(x => x.Id == dependenciaId);
            if (fromApi is null) return;

            item.TieneAmbientes = fromApi.TieneAmbientes;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // Sin bloquear UI de ambientes.
        }
    }

    public void Dispose()
    {
        _notifier.RollbackByClave -= OnRollbackOptimista;
        _notifier.ItemIdCommitted -= OnItemIdCommitted;
        _notifier.RollbackUpdate -= OnRollbackEdicion;
        _notifier.DependenciaReferenciasRevisar -= OnDependenciaReferenciasRevisar;
    }
}
