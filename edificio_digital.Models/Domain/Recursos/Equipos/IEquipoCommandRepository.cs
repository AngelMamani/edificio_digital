namespace edificio_digital.Models.Domain.Recursos.Equipos;

// Puerto de escritura: altas, actualizaciones y cambio de estado.
public interface IEquipoCommandRepository
{
    // Inserta un equipo nuevo.
    Task AddAsync(Equipo equipo, CancellationToken cancellationToken = default);

    // Actualiza datos del equipo (sin historial automático aquí).
    Task UpdateAsync(Equipo equipo, CancellationToken cancellationToken = default);

    // Cambia solo el estado (OPERATIVO, MANTENIMIENTO, BAJA).
    Task SetEstadoAsync(Guid equipoId, string estado, CancellationToken cancellationToken = default);
}
