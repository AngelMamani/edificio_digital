namespace edificio_digital.Models.Domain.Recursos.HistorialUsoEquipo;

// Puerto de consultas puntuales y comprobaciones de uso abierto.
public interface IHistorialUsoEquipoQueryRepository
{
    Task<HistorialUsoEquipo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Comprueba si el equipo tiene un uso sin cerrar (un solo uso abierto por equipo).
    Task<bool> ExisteUsoAbiertoPorEquipoAsync(
        Guid equipoId,
        Guid? excludeRegistroId = null,
        CancellationToken cancellationToken = default);
}
