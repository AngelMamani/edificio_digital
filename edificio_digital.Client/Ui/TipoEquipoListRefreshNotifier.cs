using edificio_digital.Client.Services.Estructura.TiposEquipo;
using edificio_digital.Models.Estructura.TiposEquipo;

namespace edificio_digital.Client.Ui;

public class TipoEquipoListRefreshNotifier
{
    private List<TipoEquipoListItemDto>? _cachedList;
    private TipoEquipoListItemDto? _pendingAdd;
    private TipoEquipoListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<TipoEquipoListItemDto>? RollbackUpdate;

    public void SetCachedList(IReadOnlyList<TipoEquipoListItemDto> items) =>
        _cachedList = items.Select(TipoEquipoListItemMapper.Copiar).ToList();

    public List<TipoEquipoListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(TipoEquipoListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(TipoEquipoListItemDto item) =>
        _pendingAdd = TipoEquipoListItemMapper.Copiar(item);

    public TipoEquipoListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(TipoEquipoListItemDto item) =>
        _pendingUpdate = TipoEquipoListItemMapper.Copiar(item);

    public TipoEquipoListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(string codigo, Guid id) =>
        ItemIdCommitted?.Invoke(TipoEquipoListItemMapper.Clave(codigo), id);

    public void RequestRollback(string codigo) =>
        RollbackByClave?.Invoke(TipoEquipoListItemMapper.Clave(codigo));

    public void RequestRollbackUpdate(TipoEquipoListItemDto anterior) =>
        RollbackUpdate?.Invoke(TipoEquipoListItemMapper.Copiar(anterior));
}
