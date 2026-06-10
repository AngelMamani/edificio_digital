using edificio_digital.Client.Ui;
using edificio_digital.Models.Domain.Usuarios;
using edificio_digital.Models.Usuarios;

namespace edificio_digital.Client.Services.Usuarios;

public sealed class UsuarioListAdminService : IDisposable
{
    private readonly IUsuarioApiClient _api;
    private readonly UsuarioListRefreshNotifier _notifier;
    private readonly UiAlertService _alerts;
    private List<UsuarioListItemDto>? _usuarios;
    private Action? _onStateChanged;

    public UsuarioListAdminService(
        IUsuarioApiClient api,
        UsuarioListRefreshNotifier notifier,
        UiAlertService alerts)
    {
        _api = api;
        _notifier = notifier;
        _alerts = alerts;
    }

    public IReadOnlyList<UsuarioListItemDto>? Usuarios => _usuarios;
    public bool SoloActivos { get; set; }
    public int ActivosCount => _usuarios?.Count(x => x.Activo) ?? 0;

    public static bool EsCuentaSistema(UsuarioListItemDto u) =>
        UsuarioSistemaSeed.EsEmailReservado(u.Email)
        || UsuarioSistemaSeed.EsNombreUsuarioReservado(u.NombreUsuario);

    public void Subscribe(Action onStateChanged)
    {
        _onStateChanged = onStateChanged;
        _notifier.RollbackByNombreUsuario += OnRollbackOptimista;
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
            _usuarios = cache;
            if (pendienteAdd is not null)
                AplicarAltaLocal(pendienteAdd);
            if (pendienteUpdate is not null)
                AplicarCambioLocal(pendienteUpdate);

            if (pendienteAdd is not null)
                _ = CompletarListadoConPendienteAsync(pendienteAdd);

            SincronizarCache();
            NotifyStateChanged();
            return;
        }

        if (pendienteAdd is not null)
        {
            _usuarios = SoloActivos && !pendienteAdd.Activo ? [] : [pendienteAdd];
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteAdd);
            NotifyStateChanged();
            return;
        }

        if (pendienteUpdate is not null)
        {
            _usuarios = [];
            AplicarCambioLocal(pendienteUpdate);
            SincronizarCache();
            _ = CompletarListadoConPendienteAsync(pendienteUpdate);
            NotifyStateChanged();
            return;
        }

        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        try
        {
            var desdeApi = (await _api.ListAsync()).ToList();
            _usuarios = Filtrar(desdeApi);
            SincronizarCache();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo cargar el listado de usuarios.");
            _usuarios = [];
            SincronizarCache();
        }

        NotifyStateChanged();
    }

    public async Task<bool> TryEliminarPermanenteAsync(UsuarioListItemDto usuario)
    {
        if (EsCuentaSistema(usuario))
        {
            await _alerts.ToastErrorAsync("No se puede eliminar la cuenta del super administrador del sistema.");
            return false;
        }

        var confirmar = await _alerts.ConfirmEliminarPermanenteAsync($"el usuario «{usuario.NombreCompleto}»");
        if (!confirmar || _usuarios is null) return false;

        var indice = _usuarios.FindIndex(x => x.Id == usuario.Id);
        if (indice < 0) return false;

        var respaldo = UsuarioListItemMapper.Copiar(_usuarios[indice]);
        _usuarios.RemoveAt(indice);
        SincronizarCache();
        NotifyStateChanged();
        _ = _alerts.ToastSuccessAsync("Usuario eliminado.");
        _ = PersistirEliminacionAsync(respaldo, indice);
        return true;
    }

    private void OnItemIdCommitted(string nombreUsuarioClave, Guid id)
    {
        var item = _usuarios?.FirstOrDefault(x =>
            UsuarioListItemMapper.ClaveAlta(x).Equals(nombreUsuarioClave, StringComparison.OrdinalIgnoreCase));
        if (item is null) return;

        item.Id = id;
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackOptimista(string nombreUsuarioClave)
    {
        if (_usuarios is null) return;

        _usuarios.RemoveAll(x =>
            UsuarioListItemMapper.ClaveAlta(x).Equals(nombreUsuarioClave, StringComparison.OrdinalIgnoreCase));
        SincronizarCache();
        NotifyStateChanged();
    }

    private void OnRollbackEdicion(UsuarioListItemDto anterior) =>
        AplicarCambioLocal(anterior);

    private async Task CompletarListadoConPendienteAsync(UsuarioListItemDto referencia)
    {
        try
        {
            var desdeApi = Filtrar((await _api.ListAsync()).ToList());
            FusionarListado(desdeApi, referencia);
            _usuarios = desdeApi;
            SincronizarCache();
            NotifyStateChanged();
        }
        catch
        {
            await _alerts.ToastErrorAsync("No se pudo sincronizar el listado de usuarios.");
        }
    }

    private List<UsuarioListItemDto> Filtrar(List<UsuarioListItemDto> items) =>
        SoloActivos ? items.Where(x => x.Activo).ToList() : items;

    private void FusionarListado(List<UsuarioListItemDto> desdeApi, UsuarioListItemDto referencia)
    {
        var yaExiste = desdeApi.Any(x =>
            x.Id == referencia.Id
            || x.Email.Equals(referencia.Email, StringComparison.OrdinalIgnoreCase));

        if (!yaExiste && (!SoloActivos || referencia.Activo))
            desdeApi.Insert(0, referencia);
        else if (yaExiste)
        {
            var indice = desdeApi.FindIndex(x =>
                x.Id == referencia.Id
                || x.Email.Equals(referencia.Email, StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
                desdeApi[indice] = referencia;
        }
    }

    private void AplicarAltaLocal(UsuarioListItemDto item)
    {
        _usuarios ??= [];
        if (SoloActivos && !item.Activo) return;

        var indice = _usuarios.FindIndex(x =>
            x.Email.Equals(item.Email, StringComparison.OrdinalIgnoreCase));
        if (indice >= 0)
            _usuarios[indice] = item;
        else
            _usuarios.Insert(0, item);
    }

    private void AplicarCambioLocal(UsuarioListItemDto item)
    {
        _usuarios ??= [];
        var indice = _usuarios.FindIndex(x => x.Id == item.Id);

        if (SoloActivos && !item.Activo)
        {
            if (indice >= 0)
                _usuarios.RemoveAt(indice);
            return;
        }

        if (indice >= 0)
            _usuarios[indice] = item;
        else
            _usuarios.Insert(0, item);

        SincronizarCache();
        NotifyStateChanged();
    }

    private void SincronizarCache()
    {
        if (_usuarios is not null)
            _notifier.SetCachedList(_usuarios);
    }

    private void NotifyStateChanged() => _onStateChanged?.Invoke();

    private async Task PersistirEliminacionAsync(UsuarioListItemDto respaldo, int indice)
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

    private void RestaurarFila(UsuarioListItemDto respaldo, int indice)
    {
        if (_usuarios is null) return;

        var pos = Math.Min(indice, _usuarios.Count);
        _usuarios.Insert(pos, UsuarioListItemMapper.Copiar(respaldo));
        SincronizarCache();
        NotifyStateChanged();
    }

    public void Dispose()
    {
        _notifier.RollbackByNombreUsuario -= OnRollbackOptimista;
        _notifier.ItemIdCommitted -= OnItemIdCommitted;
        _notifier.RollbackUpdate -= OnRollbackEdicion;
    }
}
