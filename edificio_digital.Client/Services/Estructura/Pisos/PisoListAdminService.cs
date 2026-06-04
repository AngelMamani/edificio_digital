using edificio_digital.Models.Common;
using edificio_digital.Client.Services.Estructura.Edificios;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Models.Estructura.Pisos;

namespace edificio_digital.Client.Services.Estructura.Pisos;

public sealed class PisoListAdminService : IDisposable
{
    private readonly IPisoApiClient _api;
    private readonly IEdificioApiClient _edificioApi;
    private readonly PisoListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private readonly EdificioListRefreshNotifier _edificioNotifier;
    private List<PisoListItemDto>? _pisos;
    private IReadOnlyList<EdificioListItemDto> _edificios = [];
    private Action? _onStateChanged;

    public PisoListAdminService(
        IPisoApiClient api,
        IEdificioApiClient edificioApi,
        PisoListRefreshNotifier notifier,
        UiAlertService alerts,
        EdificioListRefreshNotifier edificioNotifier)
    {
        _api = api;
        _edificioApi = edificioApi;
        _notifier = notifier;
        _alerts = alerts;
        _edificioNotifier = edificioNotifier;
    }

    public IReadOnlyList<PisoListItemDto>? Pisos => _pisos;
    public IReadOnlyList<EdificioListItemDto> Edificios => _edificios;
    public Guid? EdificioFiltroId { get; set; }

    public string ResolverEtiquetaEdificio(Guid edificioId)
    {
        var e = _edificios.FirstOrDefault(x => x.Id == edificioId);
        return e is null ? "—" : EstructuraDisplayLabels.Edificio(e.Codigo, e.Nombre);
    }

    public int ContarPisosRegistrados(Guid edificioId) =>
        _pisos?.Count(p => p.EdificioId == edificioId) ?? 0;

    public async Task<bool> TryActualizarTotalPisosAsync(Guid edificioId, int totalPisos, CancellationToken cancellationToken = default)
    {
        if (totalPisos < 1 || totalPisos > 100)
        {
            await _alerts.ToastErrorAsync("El total de pisos debe estar entre 1 y 100.");
            return false;
        }

        try
        {
            var result = await _api.SincronizarAsync(
                new SincronizarPisosRequestDto { EdificioId = edificioId, TotalPisos = totalPisos },
                cancellationToken);

            if (!result.IsSuccess)
            {
                await _alerts.ToastErrorAsync(result.Message);
                return false;
            }

            var edificio = _edificios.FirstOrDefault(e => e.Id == edificioId);
            if (edificio is not null)
            {
                edificio.TotalPisos = totalPisos;
                edificio.TienePisos = true;
            }

            await ReloadAsync();
            await _alerts.ToastSuccessAsync($"Pisos del 1 al {totalPisos} listos (uso interno en ambientes).");
            return true;
        }
        catch (Exception ex)
        {
            await _alerts.ToastErrorAsync(ex.Message);
            return false;
        }
    }

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByClave += OnRollbackOptimista;
        _notifier.ItemIdCommitted += OnItemIdCommitted;
        _notifier.RollbackUpdate += OnRollbackEdicion;
        _notifier.PisoReferenciasRevisar += OnPisoReferenciasRevisar;
    }

    public async Task InitializeAsync()
    {
        await CargarEdificiosAsync();

        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _pisos = cache;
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
            _pisos = DebeMostrar(pendienteAdd) ? [pendienteAdd] : [];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsAmbientesDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _pisos = [];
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
        await CargarEdificiosAsync();

        try
        {
            _pisos = (await _api.ListAsync(EdificioFiltroId, soloActivos: true)).ToList();
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de pisos.");
            _pisos = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryEliminarAsync(PisoListItemDto piso)
    {
        if (piso.TieneAmbientes)
        {
            await _alerts.ToastErrorAsync("Tiene ambientes. Elimínelos primero.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync($"El piso {piso.Numero}");
        if (!confirmar || _pisos is null) return false;

        var indice = _pisos.FindIndex(x => x.Id == piso.Id);
        if (indice < 0) return false;

        var respaldo = PisoListItemMapper.Copiar(_pisos[indice]);
        _pisos.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Piso eliminado.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private async Task CargarEdificiosAsync()
    {
        try
        {
            _edificios = await _edificioApi.ListAsync(sedeId: null, soloActivos: false);
        }
        catch
        {
            _edificios = [];
        }
    }

    private void OnItemIdCommitted(string clave, Guid id)
    {
        var item = _pisos?.FirstOrDefault(x =>
            PisoListItemMapper.Clave(x.EdificioId, x.Numero).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_pisos is null) return;
        _pisos.RemoveAll(x =>
            PisoListItemMapper.Clave(x.EdificioId, x.Numero).Equals(clave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(PisoListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task CompletarListadoConPendienteAsync(PisoListItemDto referencia)
    {
        try
        {
            var desdeApi = (await _api.ListAsync(EdificioFiltroId, soloActivos: true)).ToList();
            FusionarListado(desdeApi, referencia);
            _pisos = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado de pisos.");
        }
    }

    private void FusionarListado(List<PisoListItemDto> desdeApi, PisoListItemDto referencia)
    {
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            PisoListItemMapper.Clave(x.EdificioId, x.Numero)
                .Equals(PisoListItemMapper.Clave(referencia.EdificioId, referencia.Numero), StringComparison.OrdinalIgnoreCase));

        if (!yaExiste && DebeMostrar(referencia))
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                PisoListItemMapper.Clave(x.EdificioId, x.Numero)
                    .Equals(PisoListItemMapper.Clave(referencia.EdificioId, referencia.Numero), StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private static bool DebeMostrar(PisoListItemDto item, Guid? edificioFiltroId) =>
        !edificioFiltroId.HasValue || item.EdificioId == edificioFiltroId.Value;

    private bool DebeMostrar(PisoListItemDto item) => DebeMostrar(item, EdificioFiltroId);

    private void AplicarAltaLocal(PisoListItemDto item)
    {
        _pisos ??= [];
        if (!DebeMostrar(item)) return;

        var indice = _pisos.FindIndex(x =>
            PisoListItemMapper.Clave(x.EdificioId, x.Numero)
                .Equals(PisoListItemMapper.Clave(item.EdificioId, item.Numero), StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _pisos[indice] = item;
        else
            _pisos.Insert(0, item);
    }

    private void AplicarCambioLocal(PisoListItemDto item)
    {
        _pisos ??= [];
        var indice = _pisos.FindIndex(x => x.Id == item.Id);

        if (!DebeMostrar(item))
        {
            if (indice >= 0)
                _pisos.RemoveAt(indice);
            return;
        }

        if (indice >= 0)
            _pisos[indice] = item;
        else
            _pisos.Insert(0, item);
    }

    private void SincronizarCache()
    {
        if (_pisos is not null)
            _notifier.SetCachedList(_pisos);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirEliminacionAsync(PisoListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DeletePermanenteAsync(respaldo.Id);
            if (result.IsSuccess)
            {
                _edificioNotifier.SolicitarRevisarReferenciasEdificio(respaldo.EdificioId);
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

    private void RestaurarFila(PisoListItemDto respaldo, int indice)
    {
        if (_pisos is null) return;

        var pos = Math.Min(indice, _pisos.Count);
        _pisos.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task RefrescarFlagsAmbientesDesdeApiAsync()
    {
        if (_pisos is null || _pisos.Count == 0) return;

        try
        {
            var fromApi = (await _api.ListAsync(EdificioFiltroId, soloActivos: true)).ToDictionary(x => x.Id);
            foreach (var p in _pisos)
            {
                if (fromApi.TryGetValue(p.Id, out var api))
                    p.TieneAmbientes = api.TieneAmbientes;
            }

            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            // Sin bloquear el listado.
        }
    }

    private void OnPisoReferenciasRevisar(Guid pisoId) => _ = RevisarTieneAmbientesPisoAsync(pisoId);

    private async Task RevisarTieneAmbientesPisoAsync(Guid pisoId)
    {
        if (_pisos is null) return;

        var item = _pisos.FirstOrDefault(x => x.Id == pisoId);
        if (item is null) return;

        try
        {
            var fromApi = (await _api.ListAsync(EdificioFiltroId, soloActivos: false))
                .FirstOrDefault(x => x.Id == pisoId);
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
        _notifier.PisoReferenciasRevisar -= OnPisoReferenciasRevisar;
    }
}
