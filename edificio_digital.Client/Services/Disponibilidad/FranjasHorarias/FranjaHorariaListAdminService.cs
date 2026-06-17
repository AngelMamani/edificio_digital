using edificio_digital.Client.Ui;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;

public sealed class FranjaHorariaListAdminService : IDisposable
{
    private readonly IFranjaHorariaApiClient _api;
    private readonly FranjaHorariaListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private List<FranjaHorariaListItemDto>? _todas;
    private int _filtroDia;
    private bool _cargandoInicial;
    private Action? _onStateChanged;

    public FranjaHorariaListAdminService(
        IFranjaHorariaApiClient api,
        FranjaHorariaListRefreshNotifier notifier,
        UiAlertService alerts)
    {
        _api = api;
        _notifier = notifier;
        _alerts = alerts;
    }

    public bool CargandoInicial => _cargandoInicial;

    public int FiltroDia
    {
        get => _filtroDia;
        set
        {
            if (_filtroDia == value) return;
            _filtroDia = value;
            NotifyStateChanged();
        }
    }

    public IReadOnlyList<FranjaHorariaListItemDto>? FranjasVisibles => AplicarFiltro(_todas);

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByClave += OnRollbackOptimista;
        _notifier.ItemIdCommitted += OnItemIdCommitted;
        _notifier.RollbackUpdate += OnRollbackEdicion;
    }

    public async Task<bool> TryEliminarAsync(FranjaHorariaListItemDto franja)
    {
        if (franja.TieneDisponibilidades)
        {
            await _alerts.ToastErrorAsync(HorarioReservasUiLabels.EnUso);
            return false;
        }

        var etiqueta = FranjaHorariaDisplayLabels.Resumen(franja);
        if (!await _alerts.ConfirmAsync($"¿Eliminar {etiqueta}?", confirmText: "Eliminar"))
            return false;

        if (_todas is null) return false;

        var indice = _todas.FindIndex(x => x.Id == franja.Id);
        if (indice < 0) return false;

        var respaldo = FranjaHorariaListItemMapper.Copiar(_todas[indice]);
        _todas.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync(HorarioReservasUiLabels.Eliminado);
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    public async Task InitializeAsync()
    {
        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _todas = cache;
            if (pendienteAdd is not null) AplicarAltaLocal(pendienteAdd);
            if (pendienteUpdate is not null) AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            NotifyStateChanged();
            _ = SincronizarDesdeApiAsync();
            return;
        }

        if (pendienteAdd is not null)
        {
            _todas = [pendienteAdd];
            SincronizarCache();
            NotifyStateChanged();
            _ = SincronizarDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _todas = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            NotifyStateChanged();
            _ = SincronizarDesdeApiAsync();
            return;
        }

        await CargarDesdeApiAsync(mostrarEsqueleto: true);
    }

    private async Task SincronizarDesdeApiAsync()
    {
        try
        {
            var desdeApi = (await _api.ListAsync())
                .OrderBy(f => f.DiaSemana)
                .ThenBy(f => f.HoraInicio)
                .ToList();

            _todas = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync(HorarioReservasUiLabels.ErrorSincronizar);
        }
    }

    private async Task CargarDesdeApiAsync(bool mostrarEsqueleto)
    {
        if (mostrarEsqueleto)
        {
            _cargandoInicial = true;
            NotifyStateChanged();
        }

        try
        {
            _todas = (await _api.ListAsync())
                .OrderBy(f => f.DiaSemana)
                .ThenBy(f => f.HoraInicio)
                .ToList();
            SincronizarCache();
        }
        catch
        {
            _todas = [];
            await _alerts.ToastErrorAsync(HorarioReservasUiLabels.ErrorListado);
            SincronizarCache();
        }
        finally
        {
            _cargandoInicial = false;
            NotifyStateChanged();
        }
    }

    private IReadOnlyList<FranjaHorariaListItemDto>? AplicarFiltro(List<FranjaHorariaListItemDto>? origen)
    {
        if (origen is null) return null;
        if (_filtroDia <= 0) return origen;

        return origen
            .Where(f => f.DiaSemana == _filtroDia)
            .ToList();
    }

    private void OnItemIdCommitted(string clave, Guid id)
    {
        var item = _todas?.FirstOrDefault(x => FranjaHorariaListItemMapper.Clave(x) == clave);
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_todas is null) return;
        _todas.RemoveAll(x => FranjaHorariaListItemMapper.Clave(x) == clave);
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(FranjaHorariaListItemDto anterior) =>
        AplicarCambioLocal(anterior);

    private void AplicarAltaLocal(FranjaHorariaListItemDto item)
    {
        _todas ??= [];
        var clave = FranjaHorariaListItemMapper.Clave(item);
        var indice = _todas.FindIndex(x => FranjaHorariaListItemMapper.Clave(x) == clave);
        if (indice >= 0)
            _todas[indice] = item;
        else
            _todas.Insert(0, item);
    }

    private void AplicarCambioLocal(FranjaHorariaListItemDto item)
    {
        _todas ??= [];
        var indice = _todas.FindIndex(x => x.Id == item.Id);
        if (indice >= 0)
            _todas[indice] = item;
        else
            _todas.Insert(0, item);

        SincronizarCache();
        NotifyStateChanged();
    }

    private void SincronizarCache()
    {
        if (_todas is not null)
            _notifier.SetCachedList(_todas);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirEliminacionAsync(FranjaHorariaListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DeleteAsync(respaldo.Id);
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

    private void RestaurarFila(FranjaHorariaListItemDto respaldo, int indice)
    {
        if (_todas is null) return;

        var pos = Math.Min(indice, _todas.Count);
        _todas.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    public void Dispose()
    {
        _notifier.RollbackByClave -= OnRollbackOptimista;
        _notifier.ItemIdCommitted -= OnItemIdCommitted;
        _notifier.RollbackUpdate -= OnRollbackEdicion;
    }
}
