namespace edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;

// Puerto de lectura: listado del historial de uso de equipos.
public interface IHistorialUsoEquipoRepository
{
    Task<IReadOnlyList<HistorialUsoEquipo>> ListAsync(
        Guid? equipoId = null,
        Guid? ambienteId = null,
        Guid? usuarioId = null,
        bool soloUsosAbiertos = false,
        CancellationToken cancellationToken = default);
}
