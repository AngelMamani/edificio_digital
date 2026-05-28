// Notificador de UI (Presentation): listado de sedes, alta/edición optimista y caché instantáneo.
using edificio_digital.Models.Estructura.Sedes;

namespace edificio_digital.Client.Ui;

public class SedeListRefreshNotifier
{
    private List<SedeListItemDto>? _cachedList;
    private SedeListItemDto? _pendingAdd;
    private SedeListItemDto? _pendingUpdate;

    public event Action<string>? RollbackByCodigo;
    public event Action<string, Guid>? ItemIdCommitted;
    public event Action<SedeListItemDto>? RollbackUpdate;
    public event Action<Guid>? SedeConEdificiosMarcada;
    public event Action<Guid>? SedeReferenciasRevisar;

    public void SetCachedList(IReadOnlyList<SedeListItemDto> items) =>
        _cachedList = items.Select(Copiar).ToList();

    public List<SedeListItemDto>? GetCachedListCopy() =>
        _cachedList?.Select(Copiar).ToList();

    public void QueuePendingAdd(SedeListItemDto item) => _pendingAdd = Copiar(item);

    public SedeListItemDto? TakePendingAdd()
    {
        var item = _pendingAdd;
        _pendingAdd = null;
        return item;
    }

    public void QueuePendingUpdate(SedeListItemDto item) => _pendingUpdate = Copiar(item);

    public SedeListItemDto? TakePendingUpdate()
    {
        var item = _pendingUpdate;
        _pendingUpdate = null;
        return item;
    }

    public void CommitCreatedId(string codigo, Guid id) => ItemIdCommitted?.Invoke(codigo, id);

    public void RequestRollback(string codigo) => RollbackByCodigo?.Invoke(codigo);

    public void RequestRollbackUpdate(SedeListItemDto anterior) => RollbackUpdate?.Invoke(Copiar(anterior));

    public void SolicitarRevisarReferenciasSede(Guid sedeId) =>
        SedeReferenciasRevisar?.Invoke(sedeId);

    public void MarcarSedeConEdificios(Guid sedeId)
    {
        if (_cachedList is not null)
        {
            var item = _cachedList.FirstOrDefault(x => x.Id == sedeId);
            if (item is not null)
                item.TieneEdificios = true;
        }

        SedeConEdificiosMarcada?.Invoke(sedeId);
    }

    private static SedeListItemDto Copiar(SedeListItemDto s) => new()
    {
        Id = s.Id,
        Codigo = s.Codigo,
        Nombre = s.Nombre,
        Direccion = s.Direccion,
        Activo = s.Activo,
        TieneEdificios = s.TieneEdificios
    };
}
