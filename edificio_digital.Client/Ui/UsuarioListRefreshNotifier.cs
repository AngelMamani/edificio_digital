using edificio_digital.Client.Services.Usuarios;
using edificio_digital.Models.Usuarios;

namespace edificio_digital.Client.Ui;

public class UsuarioListRefreshNotifier
{
    private List<UsuarioListItemDto>? _cachedList;
    private UsuarioListItemDto? _pendingAdd;
    private UsuarioListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByNombreUsuario;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<UsuarioListItemDto>? RollbackUpdate;

    public void SetCachedList(IReadOnlyList<UsuarioListItemDto> items) =>
        _cachedList = items.Select(UsuarioListItemMapper.Copiar).ToList();

    public List<UsuarioListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(UsuarioListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(UsuarioListItemDto item) =>
        _pendingAdd = UsuarioListItemMapper.Copiar(item);

    public UsuarioListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(UsuarioListItemDto item) =>
        _pendingUpdate = UsuarioListItemMapper.Copiar(item);

    public UsuarioListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(string nombreUsuarioClave, Guid id) =>
        ItemIdCommitted?.Invoke(nombreUsuarioClave, id);

    public void RequestRollback(string nombreUsuarioClave) =>
        RollbackByNombreUsuario?.Invoke(nombreUsuarioClave);

    public void RequestRollbackUpdate(UsuarioListItemDto anterior) =>
        RollbackUpdate?.Invoke(UsuarioListItemMapper.Copiar(anterior));
}
