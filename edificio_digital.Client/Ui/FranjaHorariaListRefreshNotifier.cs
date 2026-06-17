using edificio_digital.Client.Services.Disponibilidad.FranjasHorarias;
using edificio_digital.Models.Disponibilidad.FranjasHorarias;

namespace edificio_digital.Client.Ui;

public class FranjaHorariaListRefreshNotifier
{
    private List<FranjaHorariaListItemDto>? _cachedList;
    private FranjaHorariaListItemDto? _pendingAdd;
    private FranjaHorariaListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<FranjaHorariaListItemDto>? RollbackUpdate;

    public void SetCachedList(IReadOnlyList<FranjaHorariaListItemDto> items) =>
        _cachedList = items.Select(FranjaHorariaListItemMapper.Copiar).ToList();

    public List<FranjaHorariaListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(FranjaHorariaListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(FranjaHorariaListItemDto item) =>
        _pendingAdd = FranjaHorariaListItemMapper.Copiar(item);

    public FranjaHorariaListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(FranjaHorariaListItemDto item) =>
        _pendingUpdate = FranjaHorariaListItemMapper.Copiar(item);

    public FranjaHorariaListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(string clave, Guid id) => ItemIdCommitted?.Invoke(clave, id);

    public void RequestRollback(string clave) => RollbackByClave?.Invoke(clave);

    public void RequestRollbackUpdate(FranjaHorariaListItemDto anterior) =>
        RollbackUpdate?.Invoke(FranjaHorariaListItemMapper.Copiar(anterior));
}
