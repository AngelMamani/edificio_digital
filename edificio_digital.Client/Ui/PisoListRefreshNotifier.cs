using edificio_digital.Client.Services.Estructura.Pisos;
using edificio_digital.Models.Estructura.Pisos;

namespace edificio_digital.Client.Ui;

public class PisoListRefreshNotifier
{
    private List<PisoListItemDto>? _cachedList;
    private PisoListItemDto? _pendingAdd;
    private PisoListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<PisoListItemDto>? RollbackUpdate;
    public event Action<Guid>? PisoReferenciasRevisar;

    public void SetCachedList(IReadOnlyList<PisoListItemDto> items) =>
        _cachedList = items.Select(PisoListItemMapper.Copiar).ToList();

    public List<PisoListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(PisoListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(PisoListItemDto item) => _pendingAdd = PisoListItemMapper.Copiar(item);

    public PisoListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(PisoListItemDto item) => _pendingUpdate = PisoListItemMapper.Copiar(item);

    public PisoListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(Guid edificioId, int numero, Guid id) =>
        ItemIdCommitted?.Invoke(PisoListItemMapper.Clave(edificioId, numero), id);

    public void RequestRollback(Guid edificioId, int numero) =>
        RollbackByClave?.Invoke(PisoListItemMapper.Clave(edificioId, numero));

    public void RequestRollbackUpdate(PisoListItemDto anterior) =>
        RollbackUpdate?.Invoke(PisoListItemMapper.Copiar(anterior));

    public void MarcarPisoConAmbientes(Guid pisoId)
    {
        if (_cachedList is not null)
        {
            var item = _cachedList.FirstOrDefault(x => x.Id == pisoId);
            if (item is not null)
                item.TieneAmbientes = true;
        }

        PisoReferenciasRevisar?.Invoke(pisoId);
    }

    public void SolicitarRevisarReferenciasPiso(Guid pisoId) =>
        PisoReferenciasRevisar?.Invoke(pisoId);
}
