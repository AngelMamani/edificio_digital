namespace edificio_digital.Models.Domain.Recursos.Equipos;

// Puerto de consultas puntuales y comprobaciones de unicidad.
public interface IEquipoQueryRepository
{
    // Obtiene un equipo por id o null si no existe.
    Task<Equipo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // Comprueba si el código patrimonial ya existe (índice único global en BD).
    Task<bool> ExistsByCodigoPatrimonialAsync(
        string codigoPatrimonial,
        Guid? excludeEquipoId = null,
        CancellationToken cancellationToken = default);
}
