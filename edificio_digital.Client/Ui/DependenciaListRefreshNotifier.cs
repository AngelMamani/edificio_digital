using edificio_digital.Client.Services.Estructura.Dependencias;
using edificio_digital.Models.Estructura.Dependencias;

namespace edificio_digital.Client.Ui;

public class DependenciaListRefreshNotifier
{
    private List<DependenciaListItemDto>? _cachedList;
    private DependenciaListItemDto? _pendingAdd;
    private DependenciaListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByClave;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<DependenciaListItemDto>? RollbackUpdate;
    public event Action<Guid>? DependenciaReferenciasRevisar;

    public void SetCachedList(IReadOnlyList<DependenciaListItemDto> items) =>
        _cachedList = items.Select(DependenciaListItemMapper.Copiar).ToList();

    public List<DependenciaListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(DependenciaListItemMapper.Copiar).ToList();

    public void QueuePendingAdd(DependenciaListItemDto item) =>
        _pendingAdd = DependenciaListItemMapper.Copiar(item);

    public DependenciaListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(DependenciaListItemDto item) =>
        _pendingUpdate = DependenciaListItemMapper.Copiar(item);

    public DependenciaListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(Guid sedeId, string codigo, Guid id) =>
        ItemIdCommitted?.Invoke(DependenciaListItemMapper.Clave(sedeId, codigo), id);

    public void RequestRollback(Guid sedeId, string codigo) =>
        RollbackByClave?.Invoke(DependenciaListItemMapper.Clave(sedeId, codigo));

    public void RequestRollbackUpdate(DependenciaListItemDto anterior) =>
        RollbackUpdate?.Invoke(DependenciaListItemMapper.Copiar(anterior));

    public void MarcarDependenciaConAmbientes(Guid dependenciaId)
    {
        if (_cachedList is not null)
        {
            var item = _cachedList.FirstOrDefault(x => x.Id == dependenciaId);
            if (item is not null)
                item.TieneAmbientes = true;
        }

        DependenciaReferenciasRevisar?.Invoke(dependenciaId);
    }

    public void SolicitarRevisarReferenciasDependencia(Guid dependenciaId) =>
        DependenciaReferenciasRevisar?.Invoke(dependenciaId);
}
