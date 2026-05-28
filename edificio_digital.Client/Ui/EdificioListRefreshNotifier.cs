using edificio_digital.Client.Services.Estructura.Edificios;
using edificio_digital.Models.Estructura.Edificios;

namespace edificio_digital.Client.Ui;

public class EdificioListRefreshNotifier
{
    private List<EdificioListItemDto>? _cachedList;
    private EdificioListItemDto? _pendingAdd;
    private EdificioListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<EdificioListItemDto>? RollbackUpdate;
    public event Action<Guid>? EdificioReferenciasRevisar;

    public void SetCachedList(IReadOnlyList<EdificioListItemDto> items) =>
        _cachedList = items.Select(Copiar).ToList();

    public List<EdificioListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(Copiar).ToList();

    public void QueuePendingAdd(EdificioListItemDto item) => _pendingAdd = Copiar(item);

    public EdificioListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(EdificioListItemDto item) => _pendingUpdate = Copiar(item);

    public EdificioListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(Guid sedeId, string codigo, Guid id) =>
        ItemIdCommitted?.Invoke(EdificioListItemMapper.Clave(sedeId, codigo), id);

    public void RequestRollback(Guid sedeId, string codigo) =>
        RollbackByClave?.Invoke(EdificioListItemMapper.Clave(sedeId, codigo));

    public void RequestRollbackUpdate(EdificioListItemDto anterior) =>
        RollbackUpdate?.Invoke(Copiar(anterior));

    public void MarcarEdificioConPisos(Guid edificioId)
    {
        if (_cachedList is not null)
        {
            var item = _cachedList.FirstOrDefault(x => x.Id == edificioId);
            if (item is not null)
                item.TienePisos = true;
        }

        EdificioReferenciasRevisar?.Invoke(edificioId);
    }

    public void SolicitarRevisarReferenciasEdificio(Guid edificioId) =>
        EdificioReferenciasRevisar?.Invoke(edificioId);

    private static EdificioListItemDto Copiar(EdificioListItemDto e) => EdificioListItemMapper.Copiar(e);
}
