using edificio_digital.Client.Services.Estructura.TiposAmbiente;
using edificio_digital.Models.Estructura.TiposAmbiente;

namespace edificio_digital.Client.Ui;

public class TipoAmbienteListRefreshNotifier
{
    private List<TipoAmbienteListItemDto>? _cachedList;
    private TipoAmbienteListItemDto? _pendingAdd;
    private TipoAmbienteListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<TipoAmbienteListItemDto>? RollbackUpdate;

    public void SetCachedList(IReadOnlyList<TipoAmbienteListItemDto> items) =>
        _cachedList = items.Select(TipoAmbienteListItemMapper.Copiar).ToList();

    public List<TipoAmbienteListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(TipoAmbienteListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(TipoAmbienteListItemDto item) =>
        _pendingAdd = TipoAmbienteListItemMapper.Copiar(item);

    public TipoAmbienteListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(TipoAmbienteListItemDto item) =>
        _pendingUpdate = TipoAmbienteListItemMapper.Copiar(item);

    public TipoAmbienteListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(string codigo, Guid id) =>
        ItemIdCommitted?.Invoke(TipoAmbienteListItemMapper.Clave(codigo), id);

    public void RequestRollback(string codigo) =>
        RollbackByClave?.Invoke(TipoAmbienteListItemMapper.Clave(codigo));

    public void RequestRollbackUpdate(TipoAmbienteListItemDto anterior) =>
        RollbackUpdate?.Invoke(TipoAmbienteListItemMapper.Copiar(anterior));
}
