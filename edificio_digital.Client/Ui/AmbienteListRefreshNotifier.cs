using edificio_digital.Client.Services.Estructura.Ambientes;
using edificio_digital.Models.Estructura.Ambientes;

namespace edificio_digital.Client.Ui;

public class AmbienteListRefreshNotifier
{
    private List<AmbienteListItemDto>? _cachedList;
    private AmbienteListItemDto? _pendingAdd;
    private AmbienteListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<AmbienteListItemDto>? RollbackUpdate;

    public void SetCachedList(IReadOnlyList<AmbienteListItemDto> items) =>
        _cachedList = items.Select(AmbienteListItemMapper.Copiar).ToList();

    public List<AmbienteListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(AmbienteListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(AmbienteListItemDto item) =>
        _pendingAdd = AmbienteListItemMapper.Copiar(item);

    public AmbienteListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(AmbienteListItemDto item) =>
        _pendingUpdate = AmbienteListItemMapper.Copiar(item);

    public AmbienteListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(Guid pisoId, string codigo, Guid id) =>
        ItemIdCommitted?.Invoke(AmbienteListItemMapper.Clave(pisoId, codigo), id);

    public void RequestRollback(Guid pisoId, string codigo) =>
        RollbackByClave?.Invoke(AmbienteListItemMapper.Clave(pisoId, codigo));

    public void RequestRollbackUpdate(AmbienteListItemDto anterior) =>
        RollbackUpdate?.Invoke(AmbienteListItemMapper.Copiar(anterior));
}
