namespace edificio_digital.Models.Domain.Auditoria.HistorialMovimientoGlobal;

public interface IHistorialMovimientoGlobalRepository
{
    Task<IReadOnlyList<HistorialMovimientoGlobal>> ListAsync(
        string? entidad = null,
        string? entidadId = null,
        string? accion = null,
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken cancellationToken = default);
}
