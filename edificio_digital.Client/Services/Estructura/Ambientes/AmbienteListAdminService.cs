using edificio_digital.Models.Common;
using edificio_digital.Client.Services.Estructura.Dependencias;
using edificio_digital.Client.Services.Estructura.Edificios;
using edificio_digital.Client.Services.Estructura.Pisos;
using edificio_digital.Client.Services.Estructura.Sedes;
using edificio_digital.Models.Estructura.Sedes;
using edificio_digital.Client.Ui;
using edificio_digital.Models.Estructura.Ambientes;
using edificio_digital.Models.Estructura.Dependencias;
using edificio_digital.Models.Estructura.Edificios;
using edificio_digital.Models.Estructura.Pisos;
using edificio_digital.Models.Estructura.TiposAmbiente;
using edificio_digital.Client.Services.Estructura.TiposAmbiente;

namespace edificio_digital.Client.Services.Estructura.Ambientes;

public sealed class AmbienteListAdminService : IDisposable
{
    private readonly IAmbienteApiClient _api;
    private readonly ISedeApiClient _sedeApi;
    private readonly IPisoApiClient _pisoApi;
    private readonly IEdificioApiClient _edificioApi;
    private readonly IDependenciaApiClient _dependenciaApi;
    private readonly AmbienteListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private readonly PisoListRefreshNotifier _pisoNotifier;
    private readonly DependenciaListRefreshNotifier _dependenciaNotifier;
    private readonly ITipoAmbienteApiClient _tipoAmbienteApi;
    private List<AmbienteListItemDto>? _ambientes;
    private IReadOnlyList<SedeListItemDto> _sedes = [];
    private IReadOnlyList<PisoListItemDto> _pisos = [];
    private IReadOnlyList<EdificioListItemDto> _edificios = [];
    private IReadOnlyList<DependenciaListItemDto> _dependencias = [];
    private Dictionary<string, string> _nombresTipoPorCodigo = new(StringComparer.OrdinalIgnoreCase);
    private Action? _onStateChanged;

    public AmbienteListAdminService(
        IAmbienteApiClient api,
        ISedeApiClient sedeApi,
        IPisoApiClient pisoApi,
        IEdificioApiClient edificioApi,
        IDependenciaApiClient dependenciaApi,
        ITipoAmbienteApiClient tipoAmbienteApi,
        AmbienteListRefreshNotifier notifier,
        UiAlertService alerts,
        PisoListRefreshNotifier pisoNotifier,
        DependenciaListRefreshNotifier dependenciaNotifier)
    {
        _api = api;
        _sedeApi = sedeApi;
        _pisoApi = pisoApi;
        _edificioApi = edificioApi;
        _dependenciaApi = dependenciaApi;
        _tipoAmbienteApi = tipoAmbienteApi;
        _notifier = notifier;
        _alerts = alerts;
        _pisoNotifier = pisoNotifier;
        _dependenciaNotifier = dependenciaNotifier;
    }

    public IReadOnlyList<AmbienteListItemDto>? Ambientes => _ambientes;

    public Guid? SedeFiltroId { get; set; }
    public Guid? EdificioFiltroId { get; set; }
    public Guid? PisoFiltroId { get; set; }

    public bool PisoFiltroHabilitado =>
        EdificioFiltroId.HasValue && EdificioFiltroId.Value != Guid.Empty;

    public bool HayPisosConfigurados => _pisos.Count > 0;

    public IReadOnlyList<SedeListItemDto> SedesActivas =>
        _sedes.Where(s => s.Activo).OrderBy(s => s.Nombre).ToList();

    public IReadOnlyList<EdificioListItemDto> EdificiosParaFiltro
    {
        get
        {
            var query = _edificios.Where(e => e.Activo);
            if (SedeFiltroId.HasValue && SedeFiltroId.Value != Guid.Empty)
                query = query.Where(e => e.SedeId == SedeFiltroId.Value);

            return query.OrderBy(e => e.Nombre).ToList();
        }
    }

    public IReadOnlyList<PisoListItemDto> PisosParaFiltro
    {
        get
        {
            if (!PisoFiltroHabilitado)
                return [];

            return _pisos
                .Where(p => p.EdificioId == EdificioFiltroId!.Value && p.Activo)
                .OrderBy(p => p.Numero)
                .ToList();
        }
    }

    public async Task OnSedeFiltroChangedAsync()
    {
        EdificioFiltroId = null;
        PisoFiltroId = null;
        await ReloadAsync();
    }

    public async Task OnEdificioFiltroChangedAsync()
    {
        PisoFiltroId = null;
        await ReloadAsync();
    }

    public string ResolverNombreSedePorPiso(Guid pisoId)
    {
        var piso = _pisos.FirstOrDefault(x => x.Id == pisoId);
        if (piso is null) return "—";

        var edificio = _edificios.FirstOrDefault(x => x.Id == piso.EdificioId);
        if (edificio is null) return "—";

        var sede = _sedes.FirstOrDefault(x => x.Id == edificio.SedeId);
        return sede is null
            ? "—"
            : EstructuraDisplayLabels.Sede(sede.Codigo, sede.Nombre);
    }

    public string ResolverEtiquetaPiso(Guid pisoId) =>
        $"Piso {ResolverNumeroPiso(pisoId)}";

    public int ResolverNumeroPiso(Guid pisoId) =>
        _pisos.FirstOrDefault(x => x.Id == pisoId)?.Numero ?? 0;

    public string ResolverEdificioAmbiente(AmbienteListItemDto a) =>
        !string.IsNullOrWhiteSpace(a.EdificioEtiqueta) ? a.EdificioEtiqueta : ResolverEdificioAmbientePorPisoId(a.PisoId);

    public string ResolverEdificioAmbientePorPisoId(Guid pisoId)
    {
        var piso = _pisos.FirstOrDefault(x => x.Id == pisoId);
        if (piso is null) return "—";

        var edificio = _edificios.FirstOrDefault(x => x.Id == piso.EdificioId);
        return edificio is null
            ? "—"
            : EstructuraDisplayLabels.Edificio(edificio.Codigo, edificio.Nombre);
    }

    public string ResolverEtiquetaDependencia(Guid dependenciaId)
    {
        var d = _dependencias.FirstOrDefault(x => x.Id == dependenciaId);
        return d is null
            ? "—"
            : EstructuraDisplayLabels.Dependencia(d.Codigo, d.Nombre);
    }

    public string MostrarTipo(string codigoTipo) =>
        AmbienteTipoLabels.Mostrar(codigoTipo, _nombresTipoPorCodigo);

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByClave += OnRollbackOptimista;
        _notifier.ItemIdCommitted += OnItemIdCommitted;
        _notifier.RollbackUpdate += OnRollbackEdicion;
    }

    public async Task InitializeAsync()
    {
        await CargarCatalogosAsync();

        var pendienteAdd = _notifier.TakePendingAdd();
        var pendienteUpdate = _notifier.TakePendingUpdate();
        var cache = _notifier.GetCachedListCopy();

        if (cache is not null)
        {
            _ambientes = cache;
            if (pendienteAdd is not null)
                AplicarAltaLocal(pendienteAdd);
            if (pendienteUpdate is not null)
                AplicarCambioLocal(pendienteUpdate);

            if (pendienteAdd is not null)
                _ = CompletarListadoConPendienteAsync(pendienteAdd);

            SincronizarCache();
            NotifyStateChanged();
            await RefrescarFlagsReservasDesdeApiAsync();
            return;
        }

        if (pendienteAdd is not null)
        {
            _ambientes = DebeMostrar(pendienteAdd) ? [pendienteAdd] : [];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            await RefrescarFlagsReservasDesdeApiAsync();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _ambientes = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteUpdate);
            NotifyStateChanged();
            await RefrescarFlagsReservasDesdeApiAsync();
            return;
        }

        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        await CargarCatalogosAsync();

        try
        {
            var pisoApi = TieneFiltroPisoEspecifico() ? PisoFiltroId : null;
            var desdeApi = await _api.ListAsync(pisoApi, dependenciaId: null, soloPublicables: false);
            _ambientes = desdeApi.Where(PasaFiltroUbicacion).ToList();
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de ambientes.");
            _ambientes = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryEliminarAsync(AmbienteListItemDto ambiente)
    {
        if (ambiente.TieneReservas)
        {
            await _alerts.ToastErrorAsync("Tiene reservas. No se puede eliminar.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync(
            $"«{EstructuraDisplayLabels.Ambiente(ambiente.Codigo, ambiente.Nombre)}»");
        if (!confirmar || _ambientes is null) return false;

        var indice = _ambientes.FindIndex(x => x.Id == ambiente.Id);
        if (indice < 0) return false;

        var respaldo = AmbienteListItemMapper.Copiar(_ambientes[indice]);
        _ambientes.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Ambiente eliminado.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private async Task CargarCatalogosAsync()
    {
        try
        {
            _sedes = await _sedeApi.ListAsync(soloActivas: false);
            _pisos = await _pisoApi.ListAsync(edificioId: null, soloActivos: false);
            _edificios = await _edificioApi.ListAsync(sedeId: null, soloActivos: false);
            _dependencias = await _dependenciaApi.ListAsync(sedeId: null, soloActivas: false);
            var tipos = await _tipoAmbienteApi.ListAsync();
            _nombresTipoPorCodigo = tipos.ToDictionary(
                t => t.Codigo.Trim().ToUpperInvariant(),
                t => t.Nombre,
                StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            _sedes = [];
            _pisos = [];
            _edificios = [];
            _dependencias = [];
            _nombresTipoPorCodigo = new(StringComparer.OrdinalIgnoreCase);
        }
    }

    private bool TieneFiltroPisoEspecifico() =>
        PisoFiltroId.HasValue && PisoFiltroId.Value != Guid.Empty;

    private bool TieneFiltroUbicacion() =>
        (SedeFiltroId.HasValue && SedeFiltroId.Value != Guid.Empty)
        || (EdificioFiltroId.HasValue && EdificioFiltroId.Value != Guid.Empty)
        || TieneFiltroPisoEspecifico();

    private bool PasaFiltroUbicacion(AmbienteListItemDto ambiente)
    {
        if (!TieneFiltroUbicacion())
            return true;

        if (TieneFiltroPisoEspecifico())
            return ambiente.PisoId == PisoFiltroId!.Value;

        var piso = _pisos.FirstOrDefault(p => p.Id == ambiente.PisoId);
        if (piso is null)
            return false;

        if (EdificioFiltroId.HasValue && EdificioFiltroId.Value != Guid.Empty)
            return piso.EdificioId == EdificioFiltroId.Value;

        if (SedeFiltroId.HasValue && SedeFiltroId.Value != Guid.Empty)
        {
            var edificio = _edificios.FirstOrDefault(e => e.Id == piso.EdificioId);
            return edificio is not null && edificio.SedeId == SedeFiltroId.Value;
        }

        return true;
    }

    private void OnItemIdCommitted(string clave, Guid id)
    {
        var item = _ambientes?.FirstOrDefault(x =>
            AmbienteListItemMapper.Clave(x.PisoId, x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string clave)
    {
        if (_ambientes is null) return;
        _ambientes.RemoveAll(x =>
            AmbienteListItemMapper.Clave(x.PisoId, x.Codigo).Equals(clave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(AmbienteListItemDto anterior)
    {
        AplicarCambioLocal(anterior);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task CompletarListadoConPendienteAsync(AmbienteListItemDto referencia)
    {
        try
        {
            var pisoApi = TieneFiltroPisoEspecifico() ? PisoFiltroId : null;
            var desdeApi = (await _api.ListAsync(pisoApi, null, soloPublicables: false))
                .Where(PasaFiltroUbicacion)
                .ToList();
            FusionarListado(desdeApi, referencia);
            _ambientes = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado.");
        }
    }

    private void FusionarListado(List<AmbienteListItemDto> desdeApi, AmbienteListItemDto referencia)
    {
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id ||
            AmbienteListItemMapper.Clave(x.PisoId, x.Codigo)
                .Equals(AmbienteListItemMapper.Clave(referencia.PisoId, referencia.Codigo), StringComparison.OrdinalIgnoreCase));

        if (!yaExiste && DebeMostrar(referencia))
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id ||
                AmbienteListItemMapper.Clave(x.PisoId, x.Codigo)
                    .Equals(AmbienteListItemMapper.Clave(referencia.PisoId, referencia.Codigo), StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private bool DebeMostrar(AmbienteListItemDto item) => PasaFiltroUbicacion(item);

    private void AplicarAltaLocal(AmbienteListItemDto item)
    {
        _ambientes ??= [];
        if (!DebeMostrar(item)) return;

        var indice = _ambientes.FindIndex(x =>
            AmbienteListItemMapper.Clave(x.PisoId, x.Codigo)
                .Equals(AmbienteListItemMapper.Clave(item.PisoId, item.Codigo), StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _ambientes[indice] = item;
        else
            _ambientes.Insert(0, item);
    }

    private void AplicarCambioLocal(AmbienteListItemDto item)
    {
        _ambientes ??= [];
        var indice = _ambientes.FindIndex(x => x.Id == item.Id);

        if (!DebeMostrar(item))
        {
            if (indice >= 0)
                _ambientes.RemoveAt(indice);
            return;
        }

        if (indice >= 0)
            _ambientes[indice] = item;
        else
            _ambientes.Insert(0, item);
    }

    private void SincronizarCache()
    {
        if (_ambientes is not null)
            _notifier.SetCachedList(_ambientes);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirEliminacionAsync(AmbienteListItemDto respaldo, int indice)
    {
        try
        {
            var result = await _api.DeletePermanenteAsync(respaldo.Id);
            if (result.IsSuccess)
            {
                _pisoNotifier.SolicitarRevisarReferenciasPiso(respaldo.PisoId);
                _dependenciaNotifier.SolicitarRevisarReferenciasDependencia(respaldo.DependenciaId);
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

    private void RestaurarFila(AmbienteListItemDto respaldo, int indice)
    {
        if (_ambientes is null) return;

        var pos = Math.Min(indice, _ambientes.Count);
        _ambientes.Insert(pos, respaldo);
        SincronizarCache();
        NotifyStateChanged();
    }

    private async Task RefrescarFlagsReservasDesdeApiAsync()
    {
        if (_ambientes is null || _ambientes.Count == 0) return;

        try
        {
            var pisoApi = TieneFiltroPisoEspecifico() ? PisoFiltroId : null;
            var fromApi = (await _api.ListAsync(pisoApi, null, soloPublicables: false))
                .Where(PasaFiltroUbicacion)
                .ToDictionary(x => x.Id);
            foreach (var a in _ambientes)
            {
                if (fromApi.TryGetValue(a.Id, out var api))
                    a.TieneReservas = api.TieneReservas;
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
